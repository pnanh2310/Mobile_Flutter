using PCM.API.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCM.API.Models.Entities
{
    public class _123_Members
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }

        public double RankLevel { get; set; } = 1000.0;
        public bool IsActive { get; set; } = true;

        public string UserId { get; set; } = string.Empty;
        public virtual ApplicationUser User { get; set; } = null!;

        public decimal WalletBalance { get; set; } = 0;
        public MemberTier Tier { get; set; } = MemberTier.Standard;
        public decimal TotalSpent { get; set; } = 0;

        [MaxLength(500)]
        public string? AvatarUrl { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(10)]
        public string? Gender { get; set; }

        // ========== NAVIGATION ==========

        public virtual ICollection<_123_Bookings> Bookings { get; set; } = new List<_123_Bookings>();
        public virtual ICollection<_123_WalletTransactions> Transactions { get; set; } = new List<_123_WalletTransactions>();

        [InverseProperty(nameof(_123_TournamentParticipants.Member))]
        public virtual ICollection<_123_TournamentParticipants> TournamentParticipants { get; set; }
            = new List<_123_TournamentParticipants>();

        public virtual ICollection<_123_Notifications> Notifications { get; set; }
            = new List<_123_Notifications>();
    }
}
