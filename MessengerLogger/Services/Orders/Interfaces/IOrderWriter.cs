using MessengerLogger.Models;

namespace MessengerLogger.Services.Orders.Interfaces;

public interface IOrderWriter
{
    Task SaveAsync(Order order, CancellationToken cancellationToken);
}
