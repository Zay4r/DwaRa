namespace MessengerLogger.Services.Orders.Dtos;

public record ExtractedOrderInfo(
    string? RecipientName,
    string? PhoneNumber,
    string? AddressLine,
    string? Product,
    string? Total,
    string? Remark,
    string? PaymentImageUrl,
    string RawCustomerInfo);
