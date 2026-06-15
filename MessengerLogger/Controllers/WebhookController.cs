using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MessengerLogger.Data;
using MessengerLogger.Models;
using MessengerLogger.Services.Orders;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MessengerLogger.Controllers;

[ApiController]
[Route("webhook")]
public class WebhookController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly ILogger<WebhookController> _logger;
    private readonly OrderConfirmationProcessor _orderConfirmationProcessor;

    public WebhookController(
        AppDbContext db,
        IConfiguration config,
        ILogger<WebhookController> logger,
        OrderConfirmationProcessor orderConfirmationProcessor)
    {
        _db = db;
        _config = config;
        _logger = logger;
        _orderConfirmationProcessor = orderConfirmationProcessor;
    }

    // ── GET /webhook — Facebook verification ────────────────────────────────

    [HttpGet]
    public IActionResult Verify(
        [FromQuery(Name = "hub.mode")] string mode,
        [FromQuery(Name = "hub.verify_token")] string token,
        [FromQuery(Name = "hub.challenge")] string challenge)
    {
        var verifyToken = _config["Facebook:VerifyToken"];

        if (mode == "subscribe" && token == verifyToken)
        {
            _logger.LogInformation("Webhook verified successfully.");
            return Ok(challenge);
        }

        _logger.LogWarning("Webhook verification failed. mode={Mode}", mode);
        return Forbid();
    }

    // ── POST /webhook — receive events ──────────────────────────────────────

    [HttpPost]
    public async Task<IActionResult> Receive()
    {
        // Enable buffering so we can read the body twice (signature + JSON)
        Request.EnableBuffering();

        var appSecret = _config["Facebook:AppSecret"] ?? string.Empty;
        var pageId    = _config["Facebook:PageId"]    ?? string.Empty;

        // 1. Read raw body for HMAC verification
        using var ms = new MemoryStream();
        await Request.Body.CopyToAsync(ms);
        var rawBody = ms.ToArray();
        Request.Body.Position = 0;
        _logger.LogInformation("Received webhook POST. Bytes={ByteCount}", rawBody.Length);

        // 2. Verify X-Hub-Signature-256
        var sigHeader = Request.Headers["X-Hub-Signature-256"].FirstOrDefault();
        if (!VerifySignature(rawBody, appSecret, sigHeader))
        {
            _logger.LogWarning("Invalid webhook signature.");
            return Unauthorized();
        }

        // 3. Parse payload
        FacebookWebhookPayload? payload;
        try
        {
            payload = await JsonSerializer.DeserializeAsync<FacebookWebhookPayload>(Request.Body);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to deserialise webhook payload.");
            return Ok(); // still 200 so Facebook doesn't retry
        }

        if (payload?.Object != "page" || payload.Entry is null)
        {
            _logger.LogInformation("Ignoring webhook payload. Object={Object} HasEntry={HasEntry}",
                payload?.Object, payload?.Entry is not null);
            return Ok();
        }

        // 4. Process before returning 200 so test deliveries are reliably stored.
        var savedCount = await ProcessPayloadAsync(payload, pageId);
        _logger.LogInformation("Webhook processing finished. SavedMessages={SavedCount}", savedCount);

        return Ok();
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static bool VerifySignature(byte[] body, string appSecret, string? sigHeader)
    {
        if (string.IsNullOrEmpty(sigHeader) || !sigHeader.StartsWith("sha256="))
            return false;

        var expected = sigHeader["sha256=".Length..];

        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(appSecret));
        var computed = Convert.ToHexString(hmac.ComputeHash(body)).ToLower();

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(computed),
            Encoding.UTF8.GetBytes(expected));
    }

    private async Task<int> ProcessPayloadAsync(FacebookWebhookPayload payload, string pageId)
    {
        var savedCount = 0;
        var confirmedOrderCount = 0;
        var skippedWithoutMessage = 0;
        var skippedDuplicate = 0;

        foreach (var entry in payload.Entry)
        {
            foreach (var msg in entry.Messaging)
            {
                // Determine PSID (always the non-page-id side)
                var psid = msg.Sender.Id == pageId ? msg.Recipient.Id : msg.Sender.Id;
                var role = msg.Sender.Id == pageId ? SenderRole.Admin : SenderRole.Customer;

                // Upsert customer
                var customer = await _db.Customers
                    .FirstOrDefaultAsync(c => c.FacebookPsid == psid);

                if (customer is null)
                {
                    customer = new Customer { FacebookPsid = psid, CreatedAt = DateTime.UtcNow };
                    _db.Customers.Add(customer);
                    await _db.SaveChangesAsync();
                }

                var savedMessages = new List<Message>();

                if (msg.Message is not null)
                {
                    // Skip duplicate mids
                    if (await _db.Messages.AnyAsync(m => m.FacebookMid == msg.Message.Mid))
                    {
                        skippedDuplicate++;
                        continue;
                    }

                    var attachmentUrl = msg.Message.Attachments?
                        .FirstOrDefault(a => a.Payload?.Url != null)?.Payload?.Url;

                    var message = new Message
                    {
                        CustomerId    = customer.Id,
                        FacebookMid   = msg.Message.Mid,
                        SenderRole    = role,
                        MessageText   = msg.Message.Text,
                        AttachmentUrl = attachmentUrl,
                        ReplyToMid    = msg.Message.ReplyTo?.Mid,
                        SentAt        = DateTimeOffset.FromUnixTimeMilliseconds(msg.Timestamp).UtcDateTime
                    };

                    _db.Messages.Add(message);
                    await _db.SaveChangesAsync();

                    savedMessages.Add(message);
                    savedCount++;
                }
                else if (msg.Reaction is null)
                {
                    skippedWithoutMessage++;
                    continue;
                }

                if (await _orderConfirmationProcessor.TryProcessAsync(
                    customer,
                    savedMessages,
                    msg,
                    pageId,
                    HttpContext.RequestAborted))
                {
                    confirmedOrderCount++;
                }
            }
        }

        try
        {
            _logger.LogInformation(
                "Processed Messenger events. Saved={SavedCount} ConfirmedOrders={ConfirmedOrderCount} SkippedWithoutMessage={SkippedWithoutMessage} SkippedDuplicate={SkippedDuplicate}",
                savedCount,
                confirmedOrderCount,
                skippedWithoutMessage,
                skippedDuplicate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving webhook messages.");
        }

        return savedCount;
    }
}
