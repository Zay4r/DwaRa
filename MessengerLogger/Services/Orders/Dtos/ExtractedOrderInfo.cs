namespace MessengerLogger.Services.Orders.Dtos;

public record ExtractedOrderInfo(
    string? RecipientName,
    string? PhoneNumber,
    string? AddressLine,
    string? Product_1,
    string? Product_2,
    string? Product_3,
    string? Product_4,
    string? Product_5,
    string? Product_6,
    string? Product_7,
    string? Product_8,
    string? Product_9,
    string? Product_10,
    string? Total,
    string? Remark,
    string? PaymentImageUrl,
    string RawCustomerInfo);
