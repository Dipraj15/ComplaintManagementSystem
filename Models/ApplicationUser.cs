using Microsoft.AspNetCore.Identity;

namespace ComplaintManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}