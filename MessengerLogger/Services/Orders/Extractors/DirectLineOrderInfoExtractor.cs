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
        var productLines = GetProductLines(lines);

        return new ExtractedOrderInfo(
            RecipientName: GetLine(lines, 0),
            PhoneNumber: GetLine(lines, 2),
            AddressLine: GetLine(lines, 1),
            Product_1: GetLine(productLines, 0),
            Product_2: GetLine(productLines, 1),
            Product_3: GetLine(productLines, 2),
            Product_4: GetLine(productLines, 3),
            Product_5: GetLine(productLines, 4),
            Product_6: GetLine(productLines, 5),
            Product_7: GetLine(productLines, 6),
            Product_8: GetLine(productLines, 7),
            Product_9: GetLine(productLines, 8),
            Product_10: GetLine(productLines, 9),
            Total: GetTotal(lines),
            Remark: GetRemark(lines),
            PaymentImageUrl: paymentImageUrl,
            RawCustomerInfo: string.Join(Environment.NewLine, lines));
    }

    private static string? GetLine(IReadOnlyList<string> lines, int index) =>
        index < lines.Count ? lines[index] : null;

    private static IReadOnlyList<string> GetProductLines(IReadOnlyList<string> lines)
    {
        if (lines.Count <= 3)
            return [];

        if (lines.Count == 4)
            return [lines[3]];

        var endExclusive = lines.Count >= 6 ? lines.Count - 2 : lines.Count - 1;
        return lines.Skip(3).Take(endExclusive - 3).ToList();
    }

    private static string? GetTotal(IReadOnlyList<string> lines)
    {
        if (lines.Count >= 6)
            return lines[^2];

        return GetLine(lines, 4);
    }

    private static string? GetRemark(IReadOnlyList<string> lines)
    {
        if (lines.Count >= 6)
            return lines[^1];

        return GetLine(lines, 5);
    }
}
