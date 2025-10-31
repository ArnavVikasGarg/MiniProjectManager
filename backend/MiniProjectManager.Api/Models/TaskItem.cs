using System.ComponentModel.DataAnnotations;

namespace MiniProjectManager.Api.Models
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public bool IsCompleted { get; set; }

        [Required]
        public Guid ProjectId { get; set; }
        public Project? Project { get; set; }
    }
}


