using System.ComponentModel.DataAnnotations;

namespace ToDoListApp.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Deadline is required")]
        public DateTime Deadline { get; set; }

        /// <summary>Stored file name on disk (GUID-prefixed)</summary>
        public string? FilePath { get; set; }

        /// <summary>Original file name shown to the user</summary>
        public string? FileName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>True when deadline is within the next 24 hours</summary>
        public bool IsUrgent
            => Deadline > DateTime.Now && Deadline <= DateTime.Now.AddHours(24);

        /// <summary>True when deadline has already passed</summary>
        public bool IsOverdue => Deadline < DateTime.Now;
    }
}
