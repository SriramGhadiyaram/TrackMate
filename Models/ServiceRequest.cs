using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SQLite;

namespace ServiceTrack.Models
{
    public class ServiceRequest
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }

        public string Status { get; set; } = "Pending";  // Default when created

        public int UserId { get; set; } // Link to Customer
    }
}
