// Week 9 Day 1 - Identity User Model
using Microsoft.AspNetCore.Identity;

namespace TaskPro.Shared.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string ? FullName { get; set; }
    }

    public class IdentityUser
    {
    }
}