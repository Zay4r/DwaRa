using MessengerLogger.Models;
using MessengerLogger.Services.Orders.Dtos;

namespace MessengerLogger.Services.Orders.Interfaces;

public interface IOrderConfirmationStrategy
{
    bool CanHandle(OrderConfirmationContext context);
    Task<Order?> BuildOrderAsync(OrderConfirmationContext context, CancellationToken cancellationToken);
}
