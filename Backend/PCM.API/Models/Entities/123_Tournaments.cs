using PCM.API.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCM.API.Models.Entities
{
    public class _123_Tournaments
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(1000)]
        public string? Description { get; set; }
        
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        
        public TournamentFormat Format { get; set; } = TournamentFormat.Knockout;
        public TournamentStatus Status { get; set; } = TournamentStatus.Open;
        
        public decimal EntryFee { get; set; } = 0;
        
        public decimal PrizePool { get; set; } = 0;
        
        public int MaxParticipants { get; set; } = 32;
        public int MinParticipants { get; set; } = 4;
        
        // JSON settings for advanced configuration
        [Column(TypeName = "nvarchar(max)")]
        public string? Settings { get; set; }
        
        [MaxLength(500)]
        public string? BannerImageUrl { get; set; }
        
        public DateTime RegistrationDeadline { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual ICollection<_123_TournamentParticipants> Participants { get; set; } = new List<_123_TournamentParticipants>();
        public virtual ICollection<_123_Matches> Matches { get; set; } = new List<_123_Matches>();
    }
}