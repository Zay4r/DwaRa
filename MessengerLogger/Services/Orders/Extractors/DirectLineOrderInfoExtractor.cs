using MessengerLogger.Models;
using MessengerLogger.Services.Orders.Dtos;
using MessengerLogger.Services.Orders.Interfaces;
using MessengerLogger.Services.Orders.Utilities;

namespace MessengerLogger.Services.Orders.Extractors;

public class DirectLineOrderInfoExtractor : IOrderInfoExtractor
{
    public ExtractedOrderInfo ExtractFromMessages(IEnumerable<Message> messages)
    {
        var orderedMessages = messages.OrderBy(m => m.SentAt).ToList();
        var text = string.Join(Environment.NewLine, orderedMessages
            .Where(m => !string.IsNullOrWhiteSpace(m.MessageText))
            .Select(m => m.MessageText));

        var paymentImageUrl = orderedMessages
            .LastOrDefault(m => !string.IsNullOrWhiteSpace(m.AttachmentUrl))
            ?.AttachmentUrl;

        return ExtractFromText(text, paymentImageUrl);
    }

    public ExtractedOrderInfo ExtractFromText(string text, string? paymentImageUrl = null)
    {
        var lines = OrderConfirmationText.GetOrderInfoLines(text);

        return new ExtractedOrderInfo(
            RecipientName: GetLine(lines, 0),
            PhoneNumber: GetLine(lines, 2),
            AddressLine: GetLine(lines, 1),
            Product: GetLine(lines, 3),
            Total: GetLine(lines, 4),
            Remark: GetLine(lines, 5),
            PaymentImageUrl: paymentImageUrl,
            RawCustomerInfo: string.Join(Environment.NewLine, lines));
    }

    private static string? GetLine(IReadOnlyList<string> lines, int index) =>
        index < lines.Count ? lines[index] : null;
}
