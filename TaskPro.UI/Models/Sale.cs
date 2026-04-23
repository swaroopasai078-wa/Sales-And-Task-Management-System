using System;

namespace SmartTaskProject.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public string ? UserId { get; set; }
        public string? ProductName { get; set; }
        public string? Email { get; set; }

        public int Quantity { get; set; }

        public double Price { get; set; }

        // ✅ IMPORTANT FIX
        public double TotalAmount { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}