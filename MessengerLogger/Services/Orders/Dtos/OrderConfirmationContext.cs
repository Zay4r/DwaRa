using MessengerLogger.Models;

namespace MessengerLogger.Services.Orders.Dtos;

public class OrderConfirmationContext
{
    public required Customer Customer { get; init; }
    public required IReadOnlyList<Message> SavedMessages { get; init; }
    public required FacebookMessaging Event { get; init; }
    public required string PageId { get; init; }
    public Message? CurrentMessage { get; init; }
}
