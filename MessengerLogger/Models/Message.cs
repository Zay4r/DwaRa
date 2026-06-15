namespace MessengerLogger.Models;

public enum SenderRole
{
    Customer = 0,
    Admin = 1
}

public class Message
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public string FacebookMid { get; set; } = string.Empty;
    public SenderRole SenderRole { get; set; }
    public string? MessageText { get; set; }
    public string? AttachmentUrl { get; set; }
    public DateTime SentAt { get; set; }
}
