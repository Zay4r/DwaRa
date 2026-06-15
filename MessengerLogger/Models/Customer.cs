namespace MessengerLogger.Models;

public class Customer
{
    public int Id { get; set; }
    public string FacebookPsid { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
