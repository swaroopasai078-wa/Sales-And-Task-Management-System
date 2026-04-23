namespace SalesAndTasksManagement.API.Models.SQL
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string ? Title { get; set; }
        public string Status { get; set; } = "Pending";

        public int EmployeeId { get; set; }
    }
}