using System.ComponentModel.DataAnnotations;
using TaskPro.UI.Data;

namespace SmartTaskProject.Models
{
    public class TaskItem
    {
        // ✅ PRIMARY KEY (MUST)
        [Key]
        public int Id { get; set; }

        // ✅ REQUIRED FIELDS
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        // 🔐 USER RELATION
        public string? UserId { get; set; }

        public ApplicationUser? User { get; set; }
    }
}