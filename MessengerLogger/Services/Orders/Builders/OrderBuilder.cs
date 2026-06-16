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
        _order.Product_1 = info.Product_1;
        _order.Product_2 = info.Product_2;
        _order.Product_3 = info.Product_3;
        _order.Product_4 = info.Product_4;
        _order.Product_5 = info.Product_5;
        _order.Product_6 = info.Product_6;
        _order.Product_7 = info.Product_7;
        _order.Product_8 = info.Product_8;
        _order.Product_9 = info.Product_9;
        _order.Product_10 = info.Product_10;
        _order.Total = info.Total;
        _order.Remark = info.Remark;
        _order.PaymentImageUrl = info.PaymentImageUrl;
        _order.RawCustomerInfo = info.RawCustomerInfo;
        return this;
    }

    public Order Build() => _order;
}
