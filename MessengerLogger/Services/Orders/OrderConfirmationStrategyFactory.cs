using MessengerLogger.Services.Orders.Dtos;
using MessengerLogger.Services.Orders.Interfaces;

namespace MessengerLogger.Services.Orders;

public class OrderConfirmationStrategyFactory : IOrderConfirmationStrategyFactory
{
    private readonly IEnumerable<IOrderConfirmationStrategy> _strategies;

    public OrderConfirmationStrategyFactory(IEnumerable<IOrderConfirmationStrategy> strategies)
    {
        _strategies = strategies;
    }

    public IOrderConfirmationStrategy? GetStrategy(OrderConfirmationContext context) =>
        _strategies.FirstOrDefault(strategy => strategy.CanHandle(context));
}
