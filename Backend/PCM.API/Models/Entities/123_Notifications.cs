using PCM.API.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCM.API.Models.Entities
{
    public class _123_Notifications
    {
        public int Id { get; set; }
        public int ReceiverId { get; set; }
        
        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;
        
        public NotificationType Type { get; set; } = NotificationType.Info;
        
        [MaxLength(500)]
        public string? LinkUrl { get; set; }
        
        public bool IsRead { get; set; } = false;
        public bool IsPinned { get; set; } = false;
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ReadDate { get; set; }
        
        // Navigation properties
        public virtual _123_Members Receiver { get; set; } = null!;
    }
}