using System.ComponentModel.DataAnnotations;

namespace MiniProjectManager.Api.DTOs
{
    public class TaskCreateRequest
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
    }

    public class TaskUpdateRequest
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class TaskResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public Guid ProjectId { get; set; }
    }
}


