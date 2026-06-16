using System.Net.Http.Json;
using System.Text.Json.Serialization;
using MessengerLogger.Models;

namespace MessengerLogger.Services.Receipts;

public class MessengerReceiptSender : IMessengerReceiptSender
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public MessengerReceiptSender(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task SendReceiptAsync(Order order, string receiptUrl, CancellationToken cancellationToken)
    {
        var pageAccessToken = _configuration["Facebook:PageAccessToken"];
        if (string.IsNullOrWhiteSpace(pageAccessToken))
            throw new InvalidOperationException("Facebook:PageAccessToken is required to send receipts through Messenger.");

        var psid = order.Customer.FacebookPsid;
        var endpoint = $"https://graph.facebook.com/v20.0/me/messages?access_token={Uri.EscapeDataString(pageAccessToken)}";

        var intro = new MessengerMessageRequest(
            new MessengerRecipient(psid),
            new MessengerMessage(
                Text: $"Receipt PDF for Order #{order.Id}: {receiptUrl}\nကျေးဇူးတင်ပါသည်။",
                Attachment: null));

        await PostMessageAsync(endpoint, intro, cancellationToken);

        var attachment = new MessengerMessageRequest(
            new MessengerRecipient(psid),
            new MessengerMessage(
                Text: null,
                Attachment: new MessengerAttachment(
                    "file",
                    new MessengerAttachmentPayload(receiptUrl, true))));

        await PostMessageAsync(endpoint, attachment, cancellationToken);
    }

    private async Task PostMessageAsync(string endpoint, MessengerMessageRequest request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(endpoint, request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException($"Messenger send failed. Status={(int)response.StatusCode} Body={body}");
        }
    }

    private record MessengerMessageRequest(
        [property: JsonPropertyName("recipient")] MessengerRecipient Recipient,
        [property: JsonPropertyName("message")] MessengerMessage Message);

    private record MessengerRecipient([property: JsonPropertyName("id")] string Id);

    private record MessengerMessage(
        [property: JsonPropertyName("text")] string? Text,
        [property: JsonPropertyName("attachment")] MessengerAttachment? Attachment);

    private record MessengerAttachment(
        [property: JsonPropertyName("type")] string Type,
        [property: JsonPropertyName("payload")] MessengerAttachmentPayload Payload);

    private record MessengerAttachmentPayload(
        [property: JsonPropertyName("url")] string Url,
        [property: JsonPropertyName("is_reusable")] bool IsReusable);
}
