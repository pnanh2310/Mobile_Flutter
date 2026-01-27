using System.ComponentModel.DataAnnotations;

namespace PCM.API.Models.DTOs
{
    public class TournamentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Format { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal EntryFee { get; set; }
        public decimal PrizePool { get; set; }
        public int MaxParticipants { get; set; }
        public int CurrentParticipants { get; set; }
        public DateTime RegistrationDeadline { get; set; }
        public string? BannerImageUrl { get; set; }
        public bool IsRegistered { get; set; }
        public bool HasPaid { get; set; }
    }

    public class TournamentDetailDto : TournamentDto
    {
        public string? Settings { get; set; }
        public List<TournamentParticipantDto> Participants { get; set; } = new List<TournamentParticipantDto>();
        public List<MatchDto> Matches { get; set; } = new List<MatchDto>();
        public TournamentStandingsDto? Standings { get; set; }
    }

    public class CreateTournamentDto
    {
        [Required(ErrorMessage = "Tournament name is required")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Start date is required")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "Format is required")]
        public string Format { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Entry fee cannot be negative")]
        public decimal EntryFee { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Prize pool cannot be negative")]
        public decimal PrizePool { get; set; }

        [Range(2, 256, ErrorMessage = "Max participants must be between 2 and 256")]
        public int MaxParticipants { get; set; } = 32;

        [Required(ErrorMessage = "Registration deadline is required")]
        public DateTime RegistrationDeadline { get; set; }

        [Url(ErrorMessage = "Invalid URL format")]
        public string? BannerImageUrl { get; set; }

        public string? Settings { get; set; }
    }

    public class TournamentParticipantDto
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string? TeamName { get; set; }
        public int? PartnerMemberId { get; set; }
        public string? PartnerName { get; set; }
        public bool HasPaid { get; set; }
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Points { get; set; }
        public int Rank { get; set; }
        public DateTime RegisteredDate { get; set; }
    }

    public class JoinTournamentDto
    {
        public string? TeamName { get; set; }
        public int? PartnerMemberId { get; set; }
    }

    public class TournamentStandingsDto
    {
        public int TournamentId { get; set; }
        public string TournamentName { get; set; } = string.Empty;
        public List<StandingRowDto> Standings { get; set; } = new List<StandingRowDto>();
    }

    public class StandingRowDto
    {
        public int Rank { get; set; }
        public int ParticipantId { get; set; }
        public string ParticipantName { get; set; } = string.Empty;
        public int Wins { get; set; }
        public int Losses { get; set; }
        public int Points { get; set; }
        public double WinRate { get; set; }
    }

    public class MatchDto
    {
        public int Id { get; set; }
        public int? TournamentId { get; set; }
        public string RoundName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public int? Team1Player1Id { get; set; }
        public string? Team1Player1Name { get; set; }
        public int? Team1Player2Id { get; set; }
        public string? Team1Player2Name { get; set; }
        public int? Team2Player1Id { get; set; }
        public string? Team2Player1Name { get; set; }
        public int? Team2Player2Id { get; set; }
        public string? Team2Player2Name { get; set; }
        public int Score1 { get; set; }
        public int Score2 { get; set; }
        public string? Details { get; set; }
        public string WinningSide { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int? NextMatchId { get; set; }
        public int? NextMatchPosition { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class UpdateMatchResultDto
    {
        [Required(ErrorMessage = "Score 1 is required")]
        [Range(0, 100, ErrorMessage = "Score must be between 0 and 100")]
        public int Score1 { get; set; }

        [Required(ErrorMessage = "Score 2 is required")]
        [Range(0, 100, ErrorMessage = "Score must be between 0 and 100")]
        public int Score2 { get; set; }

        public string? Details { get; set; } // JSON: "11-9, 5-11, 11-8"
    }
}