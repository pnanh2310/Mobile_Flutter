using PCM.API.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCM.API.Models.Entities
{
    public class _123_Bookings
    {
        public int Id { get; set; }
        public int CourtId { get; set; }
        public int MemberId { get; set; }
        
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        
        public decimal TotalPrice { get; set; }
        
        public int? TransactionId { get; set; } // Link to wallet transaction
        
        // Recurring booking
        public bool IsRecurring { get; set; } = false;
        
        [MaxLength(100)]
        public string? RecurrenceRule { get; set; } // "Weekly;Mon,Wed,Fri"
        
        public int? ParentBookingId { get; set; } // For child bookings
        
        public BookingStatus Status { get; set; } = BookingStatus.Hold;
        
        [MaxLength(500)]
        public string? Notes { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
        
        // Navigation properties
        public virtual _123_Courts Court { get; set; } = null!;
        public virtual _123_Members Member { get; set; } = null!;
        public virtual _123_WalletTransactions? Transaction { get; set; }
        public virtual _123_Bookings? ParentBooking { get; set; }
        public virtual ICollection<_123_Bookings> ChildBookings { get; set; } = new List<_123_Bookings>();
    }
}