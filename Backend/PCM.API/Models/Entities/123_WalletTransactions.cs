using PCM.API.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace PCM.API.Models.Entities
{
    public class _123_WalletTransactions
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        
        public decimal Amount { get; set; }
        
        public TransactionType Type { get; set; }
        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
        
        // Reference to related entity
        public int? RelatedBookingId { get; set; }
        public int? RelatedTournamentId { get; set; }
        public int? RelatedMatchId { get; set; }
        
        [MaxLength(1000)]
        public string? Description { get; set; }
        
        [MaxLength(500)]
        public string? ProofImageUrl { get; set; } // For deposit proof
        
        [MaxLength(50)]
        public string? TransactionReference { get; set; } // For payment gateway
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedDate { get; set; }
        
        [MaxLength(500)]
        public string? Notes { get; set; } // Admin notes
        
        // Navigation properties
        public virtual _123_Members Member { get; set; } = null!;
        public virtual _123_Bookings? Booking { get; set; }
        public virtual _123_Tournaments? Tournament { get; set; }
    }
}