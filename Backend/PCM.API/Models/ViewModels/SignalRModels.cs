namespace PCM.API.Models.ViewModels
{
    public class NotificationViewModel
    {
        public string Type { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? LinkUrl { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class CalendarUpdateViewModel
    {
        public int CourtId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? BookingId { get; set; }
    }

    public class MatchScoreUpdateViewModel
    {
        public int MatchId { get; set; }
        public int Score1 { get; set; }
        public int Score2 { get; set; }
        public string WinningSide { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class WalletUpdateViewModel
    {
        public int MemberId { get; set; }
        public decimal NewBalance { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } = string.Empty;
    }

    public class TournamentUpdateViewModel
    {
        public int TournamentId { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ParticipantsCount { get; set; }
        public DateTime? NextMatchTime { get; set; }
    }
}