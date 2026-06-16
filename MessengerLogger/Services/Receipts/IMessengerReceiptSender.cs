using MessengerLogger.Models;

namespace MessengerLogger.Services.Receipts;

public interface IMessengerReceiptSender
{
    Task SendReceiptAsync(Order order, string receiptUrl, CancellationToken cancellationToken);
}
