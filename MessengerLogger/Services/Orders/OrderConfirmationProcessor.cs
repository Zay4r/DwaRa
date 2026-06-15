using MessengerLogger.Models;
using MessengerLogger.Services.Orders.Dtos;
using MessengerLogger.Services.Orders.Interfaces;

namespace MessengerLogger.Services.Orders;

public class OrderConfirmationProcessor
{
    private readonly IOrderConfirmationStrategyFactory _strategyFactory;
    private readonly IOrderWriter _orderWriter;
    private readonly PaymentImageMarker _paymentImageMarker;
    private readonly ILogger<OrderConfirmationProcessor> _logger;

    public OrderConfirmationProcessor(
        IOrderConfirmationStrategyFactory strategyFactory,
        IOrderWriter orderWriter,
        PaymentImageMarker paymentImageMarker,
        ILogger<OrderConfirmationProcessor> logger)
    {
        _strategyFactory = strategyFactory;
        _orderWriter = orderWriter;
        _paymentImageMarker = paymentImageMarker;
        _logger = logger;
    }

    public async Task<bool> TryProcessAsync(
        Customer customer,
        IReadOnlyList<Message> savedMessages,
        FacebookMessaging eventMessage,
        string pageId,
        CancellationToken cancellationToken)
    {
        var currentMessage = savedMessages.FirstOrDefault(m => m.FacebookMid == eventMessage.Message?.Mid);
        var context = new OrderConfirmationContext
        {
            Customer = customer,
            SavedMessages = savedMessages,
            Event = eventMessage,
            PageId = pageId,
            CurrentMessage = currentMessage
        };

        await _paymentImageMarker.TryMarkAsync(context, cancellationToken);

        var strategy = _strategyFactory.GetStrategy(context);
        if (strategy is null)
            return false;

        var order = await strategy.BuildOrderAsync(context, cancellationToken);
        if (order is null)
            return false;

        await _orderWriter.SaveAsync(order, cancellationToken);
        _logger.LogInformation(
            "Order confirmed. CustomerId={CustomerId} ConfirmationType={ConfirmationType} OrderId={OrderId}",
            order.CustomerId,
            order.ConfirmationType,
            order.Id);

        return true;
    }
}
