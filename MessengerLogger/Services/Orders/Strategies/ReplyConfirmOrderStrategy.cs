using MessengerLogger.Data;
using MessengerLogger.Models;
using MessengerLogger.Services.Orders.Builders;
using MessengerLogger.Services.Orders.Dtos;
using MessengerLogger.Services.Orders.Interfaces;
using MessengerLogger.Services.Orders.Utilities;
using Microsoft.EntityFrameworkCore;

namespace MessengerLogger.Services.Orders.Strategies;

public class ReplyConfirmOrderStrategy : IOrderConfirmationStrategy
{
    private readonly AppDbContext _db;
    private readonly IOrderInfoExtractor _extractor;

    public ReplyConfirmOrderStrategy(AppDbContext db, IOrderInfoExtractor extractor)
    {
        _db = db;
        _extractor = extractor;
    }

    public bool CanHandle(OrderConfirmationContext context) =>
        context.CurrentMessage?.SenderRole == SenderRole.Admin
        && OrderConfirmationText.IsConfirmCommand(context.CurrentMessage.MessageText)
        && !string.IsNullOrWhiteSpace(context.Event.Message?.ReplyTo?.Mid);

    public async Task<Order?> BuildOrderAsync(OrderConfirmationContext context, CancellationToken cancellationToken)
    {
        var sourceMid = context.Event.Message?.ReplyTo?.Mid;
        if (string.IsNullOrWhiteSpace(sourceMid) || context.CurrentMessage is null)
            return null;

        var sourceMessage = await _db.Messages
            .FirstOrDefaultAsync(m => m.FacebookMid == sourceMid, cancellationToken);
        if (sourceMessage is null)
            return null;

        var customerMessages = await _db.Messages
            .Where(m => m.CustomerId == context.Customer.Id
                && m.SenderRole == SenderRole.Customer
                && m.SentAt <= sourceMessage.SentAt)
            .OrderByDescending(m => m.SentAt)
            .Take(8)
            .ToListAsync(cancellationToken);

        customerMessages.Reverse();
        var extractedInfo = _extractor.ExtractFromMessages(customerMessages);

        return new OrderBuilder()
            .ForCustomer(context.Customer)
            .FromSourceMessage(sourceMessage)
            .ConfirmedBy(context.CurrentMessage, OrderConfirmationType.ReplyConfirm, context.CurrentMessage.SentAt)
            .WithExtractedInfo(extractedInfo)
            .Build();
    }
}
