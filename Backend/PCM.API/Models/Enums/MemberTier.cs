namespace PCM.API.Models.Enums
{
    public enum MemberTier
    {
        Standard = 0,    // Đồng
        Silver = 1,      // Bạc
        Gold = 2,        // Vàng
        Diamond = 3      // Kim Cương
    }

    public enum BookingStatus
    {
        Hold = 0,           // Đang giữ chỗ
        PendingPayment = 1, // Chờ thanh toán
        Confirmed = 2,      // Đã xác nhận
        Cancelled = 3,      // Đã hủy
        Completed = 4       // Hoàn thành
    }

    public enum TransactionType
    {
        Deposit = 1,    // Nạp tiền
        Payment = 2,    // Thanh toán
        Withdraw = 3,   // Rút tiền
        Refund = 4,     // Hoàn tiền
        Reward = 5      // Thưởng giải
    }

    public enum TransactionStatus
    {
        Pending = 0,    // Chờ xử lý
        Completed = 1,  // Hoàn thành
        Rejected = 2,   // Từ chối
        Failed = 3      // Thất bại
    }

    public enum TournamentFormat
    {
        RoundRobin = 0, // Vòng tròn
        Knockout = 1,   // Loại trực tiếp
        Hybrid = 2      // Kết hợp
    }

    public enum TournamentStatus
    {
        Open = 0,           // Mở đăng ký
        Registering = 1,    // Đang đăng ký
        DrawCompleted = 2,  // Đã bốc thăm
        Ongoing = 3,        // Đang diễn ra
        Finished = 4        // Đã kết thúc
    }

    public enum MatchStatus
    {
        Scheduled = 0,      // Đã lên lịch
        InProgress = 1,     // Đang diễn ra
        Finished = 2,       // Đã kết thúc
        Cancelled = 3       // Đã hủy
    }

    public enum WinningSide
    {
        Team1 = 0,
        Team2 = 1,
        Draw = 2
    }

    public enum NotificationType
    {
        Info = 0,
        Success = 1,
        Warning = 2,
        Error = 3
    }
}