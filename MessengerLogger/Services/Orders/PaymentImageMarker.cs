using MessengerLogger.Data;
using MessengerLogger.Models;
using MessengerLogger.Services.Orders.Dtos;
using MessengerLogger.Services.Orders.Utilities;
using Microsoft.EntityFrameworkCore;

namespace MessengerLogger.Services.Orders;

public class PaymentImageMarker
{
    private readonly AppDbContext _db;
    private readonly ILogger<PaymentImageMarker> _logger;

    public PaymentImageMarker(AppDbContext db, ILogger<PaymentImageMarker> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<bool> TryMarkAsync(OrderConfirmationContext context, CancellationToken cancellationToken)
    {
        if (context.CurrentMessage?.SenderRole != SenderRole.Admin
            || !OrderConfirmationText.IsPaymentReceivedCommand(context.CurrentMessage.MessageText)
            || string.IsNullOrWhiteSpace(context.CurrentMessage.ReplyToMid))
        {
            return false;
        }

        var paymentMessage = await _db.Messages
            .FirstOrDefaultAsync(m => m.FacebookMid == context.CurrentMessage.ReplyToMid, cancellationToken);

        if (paymentMessage is null
            || paymentMessage.SenderRole != SenderRole.Customer
            || string.IsNullOrWhiteSpace(paymentMessage.AttachmentUrl))
        {
            return false;
        }

        paymentMessage.IsPaymentImage = true;
        paymentMessage.PaymentMarkedByMessageId = context.CurrentMessage.Id;
        paymentMessage.PaymentMarkedAt = context.CurrentMessage.SentAt;
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Payment image marked. CustomerId={CustomerId} MessageId={MessageId} MarkedByMessageId={MarkedByMessageId}",
            paymentMessage.CustomerId,
            paymentMessage.Id,
            context.CurrentMessage.Id);

        return true;
    }
}
