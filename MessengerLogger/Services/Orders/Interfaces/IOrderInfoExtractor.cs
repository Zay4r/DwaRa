using MessengerLogger.Models;
using MessengerLogger.Services.Orders.Dtos;

namespace MessengerLogger.Services.Orders.Interfaces;

public interface IOrderInfoExtractor
{
    ExtractedOrderInfo ExtractFromMessages(IEnumerable<Message> messages);
    ExtractedOrderInfo ExtractFromText(string text, string? paymentImageUrl = null);
}
