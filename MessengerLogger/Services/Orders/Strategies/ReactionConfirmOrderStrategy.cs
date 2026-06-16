using MessengerLogger.Data;
using MessengerLogger.Models;
using MessengerLogger.Services.Orders.Builders;
using MessengerLogger.Services.Orders.Dtos;
using MessengerLogger.Services.Orders.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MessengerLogger.Services.Orders.Strategies;

public class ReactionConfirmOrderStrategy : IOrderConfirmationStrategy
{
    private static readonly HashSet<string> ConfirmReactionEmojis = new(StringComparer.OrdinalIgnoreCase)
    {
        "\ud83d\udc4d",
        "\u2705",
        "\u2764",
        "\u2764\ufe0f"
    };

    private readonly AppDbContext _db;
    private readonly IOrderInfoExtractor _extractor;

    public ReactionConfirmOrderStrategy(AppDbContext db, IOrderInfoExtractor extractor)
    {
        _db = db;
        _extractor = extractor;
    }

    public bool CanHandle(OrderConfirmationContext context) =>
        context.Event.Sender.Id == context.PageId
        && context.Event.Reaction is not null
        && context.Event.Reaction.Action.Equals("react", StringComparison.OrdinalIgnoreCase)
        && ConfirmReactionEmojis.Contains(context.Event.Reaction.Emoji);

    public async Task<Order?> BuildOrderAsync(OrderConfirmationContext context, CancellationToken cancellationToken)
    {
        var reactedMid = context.Event.Reaction?.Mid;
        if (string.IsNullOrWhiteSpace(reactedMid))
            return null;

        var sourceMessage = await _db.Messages
            .FirstOrDefaultAsync(m => m.FacebookMid == reactedMid, cancellationToken);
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
            .ConfirmedBy(null, OrderConfirmationType.ReactionConfirm,
                DateTimeOffset.FromUnixTimeMilliseconds(context.Event.Timestamp).LocalDateTime)
            .WithExtractedInfo(extractedInfo)
            .Build();
    }
}
