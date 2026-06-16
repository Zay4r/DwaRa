using MessengerLogger.Models;

namespace MessengerLogger.Services.Receipts;

public interface IReceiptPdfGenerator
{
    Task<byte[]> GenerateAsync(Order order, CancellationToken cancellationToken);
}
