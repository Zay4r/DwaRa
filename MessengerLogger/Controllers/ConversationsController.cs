using MessengerLogger.Data;
using MessengerLogger.DTOs;
using MessengerLogger.Models;
using MessengerLogger.Services.Receipts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MessengerLogger.Controllers;

/// <summary>
/// Read-only API for browsing stored conversations.
///
/// Endpoints:
///   GET /api/customers                          — list all customers (paged)
///   GET /api/customers/{id}                     — single customer + their messages
///   GET /api/customers/{id}/conversation        — conversation thread for one customer
///   GET /api/messages                           — all messages (paged, filterable)
///   GET /api/messages/{id}                      — single message by DB id
///   GET /api/messages/mid/{mid}                 — single message by Facebook mid
///   GET /api/stats                              — aggregate stats
/// </summary>
[ApiController]
[Route("api")]
public class ConversationsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IReceiptPdfGenerator _receiptPdfGenerator;
    private readonly IReceiptStorage _receiptStorage;
    private readonly IMessengerReceiptSender _messengerReceiptSender;

    public ConversationsController(
        AppDbContext db,
        IReceiptPdfGenerator receiptPdfGenerator,
        IReceiptStorage receiptStorage,
        IMessengerReceiptSender messengerReceiptSender)
    {
        _db = db;
        _receiptPdfGenerator = receiptPdfGenerator;
        _receiptStorage = receiptStorage;
        _messengerReceiptSender = messengerReceiptSender;
    }

    // ── GET /api/customers ───────────────────────────────────────────────────
    // Optional query params: page (default 1), pageSize (default 20, max 100)

    [HttpGet("customers")]
    public async Task<ActionResult<PagedResult<CustomerSummaryDto>>> GetCustomers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        page     = Math.Max(1, page);

        var total = await _db.Customers.CountAsync();

        var items = await _db.Customers
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerSummaryDto(
                c.Id,
                c.FacebookPsid,
                c.CreatedAt,
                c.Messages.Count,
                c.Messages.OrderByDescending(m => m.SentAt)
                          .Select(m => (DateTime?)m.SentAt)
                          .FirstOrDefault()
            ))
            .ToListAsync();

        return Ok(new PagedResult<CustomerSummaryDto>(items, total, page, pageSize));
    }

    // ── GET /api/customers/{id} ──────────────────────────────────────────────

    [HttpGet("customers/{id:int}")]
    public async Task<ActionResult<CustomerDetailDto>> GetCustomer(int id)
    {
        var customer = await _db.Customers
            .Include(c => c.Messages.OrderBy(m => m.SentAt))
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer is null) return NotFound();

        return Ok(new CustomerDetailDto(
            customer.Id,
            customer.FacebookPsid,
            customer.CreatedAt,
            customer.Messages.Select(ToMessageDto)
        ));
    }

    // ── GET /api/customers/{id}/conversation ────────────────────────────────
    // Returns messages in chronological order — the clean "chat thread" view.
    // Optional: ?from=2024-01-01&to=2024-12-31 to narrow by date range.

    [HttpGet("customers/{id:int}/conversation")]
    public async Task<ActionResult<ConversationDto>> GetConversation(
        int id,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer is null) return NotFound();

        var query = _db.Messages.Where(m => m.CustomerId == id);

        if (from.HasValue) query = query.Where(m => m.SentAt >= from.Value);
        if (to.HasValue)   query = query.Where(m => m.SentAt <= to.Value);

        var messages = await query
            .OrderBy(m => m.SentAt)
            .Select(m => ToMessageDto(m))
            .ToListAsync();

        return Ok(new ConversationDto(customer.Id, customer.FacebookPsid, messages));
    }

    // ── GET /api/messages ────────────────────────────────────────────────────
    // Query params: page, pageSize, role (Customer|Admin), customerId, from, to

    [HttpGet("messages")]
    public async Task<ActionResult<PagedResult<MessageDto>>> GetMessages(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? role = null,
        [FromQuery] int? customerId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        pageSize = Math.Clamp(pageSize, 1, 200);
        page     = Math.Max(1, page);

        var query = _db.Messages.AsQueryable();

        if (customerId.HasValue)
            query = query.Where(m => m.CustomerId == customerId.Value);

        if (!string.IsNullOrEmpty(role) &&
            Enum.TryParse<SenderRole>(role, ignoreCase: true, out var roleEnum))
            query = query.Where(m => m.SenderRole == roleEnum);

        if (from.HasValue) query = query.Where(m => m.SentAt >= from.Value);
        if (to.HasValue)   query = query.Where(m => m.SentAt <= to.Value);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(m => m.SentAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => ToMessageDto(m))
            .ToListAsync();

        return Ok(new PagedResult<MessageDto>(items, total, page, pageSize));
    }

    // ── GET /api/messages/{id} ───────────────────────────────────────────────

    [HttpGet("messages/{id:int}")]
    public async Task<ActionResult<MessageDto>> GetMessage(int id)
    {
        var msg = await _db.Messages.FindAsync(id);
        return msg is null ? NotFound() : Ok(ToMessageDto(msg));
    }

    // ── GET /api/messages/mid/{mid} ──────────────────────────────────────────

    [HttpGet("messages/mid/{mid}")]
    public async Task<ActionResult<MessageDto>> GetMessageByMid(string mid)
    {
        var msg = await _db.Messages.FirstOrDefaultAsync(m => m.FacebookMid == mid);
        return msg is null ? NotFound() : Ok(ToMessageDto(msg));
    }

    // ── GET /api/stats ───────────────────────────────────────────────────────

    [HttpGet("stats")]
    public async Task<ActionResult<StatsDto>> GetStats()
    {
        var totalCustomers  = await _db.Customers.CountAsync();
        var totalMessages   = await _db.Messages.CountAsync();
        var customerMsgs    = await _db.Messages.CountAsync(m => m.SenderRole == SenderRole.Customer);
        var adminMsgs       = await _db.Messages.CountAsync(m => m.SenderRole == SenderRole.Admin);
        var firstMsg        = await _db.Messages.OrderBy(m => m.SentAt).Select(m => (DateTime?)m.SentAt).FirstOrDefaultAsync();
        var lastMsg         = await _db.Messages.OrderByDescending(m => m.SentAt).Select(m => (DateTime?)m.SentAt).FirstOrDefaultAsync();

        return Ok(new StatsDto(
            totalCustomers,
            totalMessages,
            customerMsgs,
            adminMsgs,
            firstMsg,
            lastMsg
        ));
    }

    [HttpGet("orders")]
    public async Task<ActionResult<PagedResult<OrderDto>>> GetOrders(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] int? customerId = null)
    {
        pageSize = Math.Clamp(pageSize, 1, 200);
        page     = Math.Max(1, page);

        var query = _db.Orders.AsQueryable();

        if (customerId.HasValue)
            query = query.Where(o => o.CustomerId == customerId.Value);

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(o => o.ConfirmedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => ToOrderDto(o))
            .ToListAsync();

        return Ok(new PagedResult<OrderDto>(items, total, page, pageSize));
    }

    [HttpGet("orders/{id:int}/receipt.pdf")]
    public async Task<IActionResult> DownloadReceipt(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null)
            return NotFound();

        var pdfBytes = await _receiptPdfGenerator.GenerateAsync(order, HttpContext.RequestAborted);
        await _receiptStorage.SaveAsync(order, pdfBytes, HttpContext.RequestAborted);

        return File(pdfBytes, "application/pdf", $"order-{order.Id}.pdf");
    }

    [HttpPost("orders/{id:int}/receipt")]
    public async Task<ActionResult<ReceiptDto>> GenerateReceipt(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null)
            return NotFound();

        var pdfBytes = await _receiptPdfGenerator.GenerateAsync(order, HttpContext.RequestAborted);
        await _receiptStorage.SaveAsync(order, pdfBytes, HttpContext.RequestAborted);

        return Ok(new ReceiptDto(
            order.Id,
            _receiptStorage.GetRelativeUrl(order.Id),
            _receiptStorage.GetPublicUrl(Request, order.Id)));
    }

    [HttpPost("orders/{id:int}/receipt/send")]
    public async Task<ActionResult<ReceiptDto>> SendReceipt(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null)
            return NotFound();

        var pdfBytes = await _receiptPdfGenerator.GenerateAsync(order, HttpContext.RequestAborted);
        await _receiptStorage.SaveAsync(order, pdfBytes, HttpContext.RequestAborted);

        var publicUrl = _receiptStorage.GetPublicUrl(Request, order.Id);
        await _messengerReceiptSender.SendReceiptAsync(order, publicUrl, HttpContext.RequestAborted);

        return Ok(new ReceiptDto(order.Id, _receiptStorage.GetRelativeUrl(order.Id), publicUrl));
    }

    // ── Projection helper ─────────────────────────────────────────────────────

    private static MessageDto ToMessageDto(Message m) => new(
        m.Id,
        m.FacebookMid,
        m.SenderRole.ToString(),
        m.MessageText,
        m.AttachmentUrl,
        m.ReplyToMid,
        m.IsPaymentImage,
        m.PaymentMarkedAt,
        m.SentAt
    );

    private static OrderDto ToOrderDto(Order o) => new(
        o.Id,
        o.CustomerId,
        o.ConfirmationType.ToString(),
        o.SourceMessageId,
        o.ConfirmationMessageId,
        o.RecipientName,
        o.PhoneNumber,
        o.AddressLine,
        o.Product_1,
        o.Product_2,
        o.Product_3,
        o.Product_4,
        o.Product_5,
        o.Product_6,
        o.Product_7,
        o.Product_8,
        o.Product_9,
        o.Product_10,
        o.Total,
        o.Remark,
        o.PaymentImageUrl,
        o.RawCustomerInfo,
        o.ConfirmedAt,
        o.CreatedAt
    );
}
