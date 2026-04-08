using System.ComponentModel.DataAnnotations;

namespace ToDo_App.Models
{
    public class TodoItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public TodoStatus Status { get; set; } = TodoStatus.Todo;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public TodoItem Clone()
        {
            return new TodoItem
            {
                Id = Id,
                Title = Title,
                Description = Description,
                Status = Status,
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt
            };
        }
    }
}
