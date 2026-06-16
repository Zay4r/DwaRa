using MessengerLogger.Models;

namespace MessengerLogger.Services.Receipts;

public interface IReceiptStorage
{
    Task<string> SaveAsync(Order order, byte[] pdfBytes, CancellationToken cancellationToken);
    string GetRelativeUrl(int orderId);
    string GetPublicUrl(HttpRequest request, int orderId);
}
