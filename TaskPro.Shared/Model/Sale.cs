using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Week 9 Day 1 - Sales Model
namespace TaskPro.Shared.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public string ? ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public string ? UserId { get; set; }
    }
}