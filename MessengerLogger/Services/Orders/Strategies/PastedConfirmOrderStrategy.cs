using MessengerLogger.Data;
using MessengerLogger.Models;
using MessengerLogger.Services.Orders.Builders;
using MessengerLogger.Services.Orders.Dtos;
using MessengerLogger.Services.Orders.Interfaces;
using MessengerLogger.Services.Orders.Utilities;
using Microsoft.EntityFrameworkCore;

namespace MessengerLogger.Services.Orders.Strategies;

public class PastedConfirmOrderStrategy : IOrderConfirmationStrategy
{
    private readonly AppDbContext _db;
    private readonly IOrderInfoExtractor _extractor;

    public PastedConfirmOrderStrategy(AppDbContext db, IOrderInfoExtractor extractor)
    {
        _db = db;
        _extractor = extractor;
    }

    public bool CanHandle(OrderConfirmationContext context) =>
        context.CurrentMessage?.SenderRole == SenderRole.Admin
        && OrderConfirmationText.HasConfirmCommandLine(context.CurrentMessage.MessageText)
        && OrderConfirmationText.GetOrderInfoLines(context.CurrentMessage.MessageText).Count >= 2;

    public async Task<Order?> BuildOrderAsync(OrderConfirmationContext context, CancellationToken cancellationToken)
    {
        if (context.CurrentMessage is null || string.IsNullOrWhiteSpace(context.CurrentMessage.MessageText))
            return null;

        var paymentImageUrl = await _db.Messages
            .Where(m => m.CustomerId == context.Customer.Id
                && m.IsPaymentImage
                && m.AttachmentUrl != null
                && m.SentAt <= context.CurrentMessage.SentAt)
            .OrderByDescending(m => m.PaymentMarkedAt ?? m.SentAt)
            .Select(m => m.AttachmentUrl)
            .FirstOrDefaultAsync(cancellationToken);

        var extractedInfo = _extractor.ExtractFromText(context.CurrentMessage.MessageText, paymentImageUrl);

        var order = new OrderBuilder()
            .ForCustomer(context.Customer)
            .FromSourceMessage(context.CurrentMessage)
            .ConfirmedBy(context.CurrentMessage, OrderConfirmationType.PastedConfirm, context.CurrentMessage.SentAt)
            .WithExtractedInfo(extractedInfo)
            .Build();

        return order;
    }
}
