
using System.ComponentModel.DataAnnotations;

namespace Jameaty.Models
{
    public class StudentActivity
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        public string Type { get; set; } = string.Empty;

        public string Status { get; set; } = "قيد الإنجاز";

        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }
    }
}
