namespace MessengerLogger.Models;

public enum OrderConfirmationType
{
    ReplyConfirm = 0,
    PastedConfirm = 1,
    ReactionConfirm = 2
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public int? SourceMessageId { get; set; }
    public Message? SourceMessage { get; set; }

    public int? ConfirmationMessageId { get; set; }
    public Message? ConfirmationMessage { get; set; }

    public OrderConfirmationType ConfirmationType { get; set; }
    public string? RecipientName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? AddressLine { get; set; }
    public string? Product_1 { get; set; }
    public string? Product_2 { get; set; }
    public string? Product_3 { get; set; }
    public string? Product_4 { get; set; }
    public string? Product_5 { get; set; }
    public string? Product_6 { get; set; }
    public string? Product_7 { get; set; }
    public string? Product_8 { get; set; }
    public string? Product_9 { get; set; }
    public string? Product_10 { get; set; }
    public string? Total { get; set; }
    public string? Remark { get; set; }
    public string? PaymentImageUrl { get; set; }
    public string RawCustomerInfo { get; set; } = string.Empty;
    public DateTime ConfirmedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
