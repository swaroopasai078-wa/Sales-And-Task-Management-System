using Microsoft.EntityFrameworkCore;
using SalesAndTasksManagement.API.Models.SQL;

namespace SalesAndTasksManagement.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<ScheduleItem> Schedules { get; set; }
    }
}