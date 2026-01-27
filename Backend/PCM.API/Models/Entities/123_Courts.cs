using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCM.API.Models.Entities
{
    public class _123_Courts
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? Description { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public decimal PricePerHour { get; set; } = 200000; // 200k VND/hour
        
        [MaxLength(50)]
        public string? CourtType { get; set; } // Indoor/Outdoor
        
        // Navigation properties
        public virtual ICollection<_123_Bookings> Bookings { get; set; } = new List<_123_Bookings>();
    }
}