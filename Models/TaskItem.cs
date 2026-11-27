using System.ComponentModel.DataAnnotations;

namespace WebApiAssignment.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsCompleted { get; set; } = false;

        // ربط العنصر بالمستخدم الذي أنشأه
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
    }
}