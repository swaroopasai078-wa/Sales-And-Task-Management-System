namespace SalesAndTasksManagement.API.Models.SQL
{
    public class Sale
    {
        public int Id { get; set; }
        public string ? ProductName { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

        public double TotalAmount { get; set; }

        public int EmployeeId { get; set; }
    }
}