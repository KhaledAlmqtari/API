using System.ComponentModel.DataAnnotations;

namespace WebApiAssignment.DTOs
{
    public class CreateUpdateTaskDto
    {
        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsCompleted { get; set; } = false;
    }
}