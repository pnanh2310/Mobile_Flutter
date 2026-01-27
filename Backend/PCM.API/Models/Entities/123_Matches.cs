using PCM.API.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCM.API.Models.Entities
{
    public class _123_Matches
    {
        public int Id { get; set; }

        public int? TournamentId { get; set; }

        [MaxLength(100)]
        public string RoundName { get; set; } = string.Empty;

        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }

        // ================= TEAM 1 =================
        public int? Team1Player1Id { get; set; }
        public int? Team1Player2Id { get; set; }

        // ================= TEAM 2 =================
        public int? Team2Player1Id { get; set; }
        public int? Team2Player2Id { get; set; }

        // ================= SCORES =================
        public int Score1 { get; set; } = 0;
        public int Score2 { get; set; } = 0;

        [MaxLength(1000)]
        public string? Details { get; set; }

        public WinningSide WinningSide { get; set; }
        public bool IsRanked { get; set; } = true;

        public MatchStatus Status { get; set; } = MatchStatus.Scheduled;

        public int? NextMatchId { get; set; }
        public int? NextMatchPosition { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }

        // ================= NAVIGATION =================

        [ForeignKey(nameof(TournamentId))]
        public virtual _123_Tournaments? Tournament { get; set; }

        [ForeignKey(nameof(Team1Player1Id))]
        public virtual _123_Members? Team1Player1 { get; set; }

        [ForeignKey(nameof(Team1Player2Id))]
        public virtual _123_Members? Team1Player2 { get; set; }

        [ForeignKey(nameof(Team2Player1Id))]
        public virtual _123_Members? Team2Player1 { get; set; }

        [ForeignKey(nameof(Team2Player2Id))]
        public virtual _123_Members? Team2Player2 { get; set; }

        [ForeignKey(nameof(NextMatchId))]
        public virtual _123_Matches? NextMatch { get; set; }
    }
}
