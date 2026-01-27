using System.ComponentModel.DataAnnotations;

namespace PCM.API.Models.DTOs
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string? ProofImageUrl { get; set; }
        public string? TransactionReference { get; set; }
        public string? Notes { get; set; }
        public int? RelatedBookingId { get; set; }
        public int? RelatedTournamentId { get; set; }
        public int? RelatedMatchId { get; set; }
    }

    public class DepositRequestDto
    {
        [Required(ErrorMessage = "Amount is required")]
        [Range(50000, 10000000, ErrorMessage = "Amount must be between 50,000 and 10,000,000 VND")]
        public decimal Amount { get; set; }

        [Url(ErrorMessage = "Invalid URL format")]
        public string? ProofImageUrl { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string? Notes { get; set; }
    }

    public class WithdrawRequestDto
    {
        [Required(ErrorMessage = "Amount is required")]
        [Range(50000, 10000000, ErrorMessage = "Amount must be between 50,000 and 10,000,000 VND")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Bank name is required")]
        [StringLength(100, ErrorMessage = "Bank name cannot exceed 100 characters")]
        public string BankName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Account number is required")]
        [StringLength(20, ErrorMessage = "Account number cannot exceed 20 characters")]
        public string AccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Account holder name is required")]
        [StringLength(100, ErrorMessage = "Account holder name cannot exceed 100 characters")]
        public string AccountHolder { get; set; } = string.Empty;
    }

    public class WalletSummaryDto
    {
        public decimal CurrentBalance { get; set; }
        public string Tier { get; set; } = string.Empty;
        public decimal TotalSpent { get; set; }
        public decimal TotalDeposit { get; set; }
        public decimal TotalWithdrawal { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal TotalReward { get; set; }
        public decimal PendingDeposit { get; set; }
        public decimal PendingWithdrawal { get; set; }
    }

    public class ApproveDepositDto
    {
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string? Notes { get; set; }
    }

    public class RejectDepositDto
    {
        [Required(ErrorMessage = "Reason is required")]
        [StringLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
        public string Reason { get; set; } = string.Empty;
    }
}