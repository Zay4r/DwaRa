using MessengerLogger.Services.Orders.Dtos;

namespace MessengerLogger.Services.Orders.Interfaces;

public interface IOrderConfirmationStrategyFactory
{
    IOrderConfirmationStrategy? GetStrategy(OrderConfirmationContext context);
}
