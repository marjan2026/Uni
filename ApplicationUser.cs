using Microsoft.AspNetCore.Identity;

namespace Jameaty.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public string UniversityNumber { get; set; } = string.Empty;
    }
}