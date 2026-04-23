using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartTaskProject.Models;
using TaskPro.UI.Data;

namespace SmartTaskProject.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // 🔥 MODEL CONFIGURATION
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ PRIMARY KEYS (VERY IMPORTANT)
            modelBuilder.Entity<TaskItem>().HasKey(t => t.Id);
            modelBuilder.Entity<Sale>().HasKey(s => s.Id);
            modelBuilder.Entity<ScheduleItem>().HasKey(s => s.Id);
        }


        // 🔥 TABLES
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<ScheduleItem> ScheduleItems { get; set; }
    }
}