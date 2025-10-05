using SQLite;

public class Service
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string ItemName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";
    public decimal TotalAmount { get; set; }
    public decimal AdvancePaid { get; set; }

    public decimal Balance => TotalAmount - AdvancePaid;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime Deadline { get; set; } = DateTime.Now.AddDays(0);

    public string ShopkeeperName { get; set; } = string.Empty; // Add this field

    [Ignore]
    public string DeadlineString => Deadline.ToString("dd MMM yyyy");

    [Ignore]
    public bool CustomerNotified { get; set; } = false;
    public Color StatusColor { get; internal set; }
    public Color DeadlineColor { get; internal set; }
}
