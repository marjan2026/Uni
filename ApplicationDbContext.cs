using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Jameaty.Models;

namespace Jameaty.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<StudentActivity> StudentActivities { get; set; } = null!;

        public DbSet<ContactMessage> ContactMessages { get; set; } = null!;

    }

}