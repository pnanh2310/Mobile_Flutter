using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCM.API.Models.Entities
{
    public class _123_TournamentParticipants
    {
        public int Id { get; set; }

        public int TournamentId { get; set; }
        public int MemberId { get; set; }

        [MaxLength(200)]
        public string? TeamName { get; set; }

        public int? PartnerMemberId { get; set; }

        public bool HasPaid { get; set; } = false;
        public int? PaymentTransactionId { get; set; }

        public DateTime RegisteredDate { get; set; } = DateTime.UtcNow;

        public int Wins { get; set; } = 0;
        public int Losses { get; set; } = 0;
        public int Points { get; set; } = 0;
        public int Rank { get; set; } = 0;

        // ========== NAVIGATION ==========

        [ForeignKey(nameof(TournamentId))]
        public virtual _123_Tournaments Tournament { get; set; } = null!;

        [ForeignKey(nameof(MemberId))]
        [InverseProperty(nameof(_123_Members.TournamentParticipants))]
        public virtual _123_Members Member { get; set; } = null!;

        [ForeignKey(nameof(PartnerMemberId))]
        public virtual _123_Members? Partner { get; set; }

        [ForeignKey(nameof(PaymentTransactionId))]
        public virtual _123_WalletTransactions? PaymentTransaction { get; set; }
    }
}
