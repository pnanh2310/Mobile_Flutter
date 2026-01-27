using System.ComponentModel.DataAnnotations;

namespace PCM.API.Models.DTOs
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? LinkUrl { get; set; }
        public bool IsRead { get; set; }
        public bool IsPinned { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ReadDate { get; set; }
    }

    public class CreateNotificationDto
    {
        [Required(ErrorMessage = "Receiver ID is required")]
        public int ReceiverId { get; set; }

        [Required(ErrorMessage = "Message is required")]
        [StringLength(1000, ErrorMessage = "Message cannot exceed 1000 characters")]
        public string Message { get; set; } = string.Empty;

        [Required(ErrorMessage = "Type is required")]
        public string Type { get; set; } = string.Empty; // Info, Success, Warning, Error

        [Url(ErrorMessage = "Invalid URL format")]
        public string? LinkUrl { get; set; }

        public bool IsPinned { get; set; }
    }

    public class NotificationStatsDto
    {
        public int Total { get; set; }
        public int Unread { get; set; }
        public int Pinned { get; set; }
    }
}