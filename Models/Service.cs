using SQLite;
using Microsoft.Maui.Graphics; // for Color

namespace ServiceTrack.Models
{
    public class Service
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Core details
        public string ItemName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Status and financials
        public string Status { get; set; } = "Pending"; // Pending, InProgress, Completed
        public decimal TotalAmount { get; set; }
        public decimal AdvancePaid { get; set; }

        // Computed (ignored in DB)
        
        public decimal Balance => TotalAmount - AdvancePaid;

        // Dates
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime Deadline { get; set; } = DateTime.Now.AddDays(0);

        // Shopkeeper linking info
        public string ShopkeeperId { get; set; } // ✅ Added for analytics filtering
        public string ShopkeeperName { get; set; } = string.Empty;
        public string ShopkeeperPhone { get; set; } = string.Empty;

        // UI convenience
        [Ignore]
        public string DeadlineString => Deadline.ToString("dd MMM yyyy");

        [Ignore]
        public bool CustomerNotified { get; set; } = false;

        [Ignore]
        public Color StatusColor { get; internal set; }

        [Ignore]
        public Color DeadlineColor { get; internal set; }
    }
}
