using MessengerLogger.Models;
using MessengerLogger.Services.Orders.Dtos;

namespace MessengerLogger.Services.Orders.Builders;

public class OrderBuilder
{
    private readonly Order _order = new();

    public OrderBuilder ForCustomer(Customer customer)
    {
        _order.CustomerId = customer.Id;
        return this;
    }

    public OrderBuilder FromSourceMessage(Message? sourceMessage)
    {
        _order.SourceMessageId = sourceMessage?.Id;
        return this;
    }

    public OrderBuilder ConfirmedBy(Message? confirmationMessage, OrderConfirmationType confirmationType, DateTime confirmedAt)
    {
        _order.ConfirmationMessageId = confirmationMessage?.Id;
        _order.ConfirmationType = confirmationType;
        _order.ConfirmedAt = confirmedAt;
        return this;
    }

    public OrderBuilder WithExtractedInfo(ExtractedOrderInfo info)
    {
        _order.RecipientName = info.RecipientName;
        _order.PhoneNumber = info.PhoneNumber;
        _order.AddressLine = info.AddressLine;
        _order.Product = info.Product;
        _order.Total = info.Total;
        _order.Remark = info.Remark;
        _order.PaymentImageUrl = info.PaymentImageUrl;
        _order.RawCustomerInfo = info.RawCustomerInfo;
        return this;
    }

    public Order Build() => _order;
}
