using System.ComponentModel.DataAnnotations;

namespace PCM.API.Models.DTOs
{
    public class MemberDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime JoinDate { get; set; }
        public double RankLevel { get; set; }
        public decimal WalletBalance { get; set; }
        public string Tier { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string? AvatarUrl { get; set; }
    }

    public class MemberDetailDto : MemberDto
    {
        public decimal TotalSpent { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public MemberStatisticsDto? Statistics { get; set; }
        public List<BookingDto>? RecentBookings { get; set; }
        public List<TransactionDto>? RecentTransactions { get; set; }
        public List<TournamentParticipantDto>? Tournaments { get; set; }
        public List<RankHistoryDto>? RankHistory { get; set; }
    }

    public class UpdateMemberDto
    {
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters")]
        public string? FullName { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        public string? PhoneNumber { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [StringLength(10)]
        public string? Gender { get; set; }

        [Url(ErrorMessage = "Invalid URL format")]
        public string? AvatarUrl { get; set; }
    }

    public class UpdateTierDto
    {
        [Required(ErrorMessage = "Tier is required")]
        public string Tier { get; set; } = string.Empty;
    }

    public class MemberStatisticsDto
    {
        public int TotalBookings { get; set; }
        public decimal TotalSpent { get; set; }
        public int TournamentsJoined { get; set; }
        public int TournamentsWon { get; set; }
        public int MatchesPlayed { get; set; }
        public int MatchesWon { get; set; }
        public double WinRate { get; set; }
    }

    public class RankHistoryDto
    {
        public DateTime Date { get; set; }
        public double Rank { get; set; }
        public string? Reason { get; set; }
    }
}