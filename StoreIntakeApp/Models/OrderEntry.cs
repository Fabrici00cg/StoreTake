namespace StoreIntakeApp.Models;

public class OrderEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public int DurationMinutes { get; set; }
}

