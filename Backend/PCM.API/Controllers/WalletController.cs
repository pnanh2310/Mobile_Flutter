using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCM.API.Data;
using PCM.API.Models.Entities;
using PCM.API.Models.Enums;
using System.Security.Claims;

namespace PCM.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WalletController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WalletController> _logger;

        public WalletController(ApplicationDbContext context, ILogger<WalletController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit([FromBody] DepositRequestDto depositDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var member = await _context._123_Members
                    .FirstOrDefaultAsync(m => m.UserId == userId);

                if (member == null)
                {
                    return Unauthorized();
                }

                // Validate amount
                if (depositDto.Amount < 50000 || depositDto.Amount > 10000000)
                {
                    return BadRequest(new
                    {
                        message = "Số tiền nạp phải từ 50,000 VNĐ đến 10,000,000 VNĐ"
                    });
                }

                // Create deposit transaction
                var transaction = new _123_WalletTransactions
                {
                    MemberId = member.Id,
                    Amount = depositDto.Amount,
                    Type = TransactionType.Deposit,
                    Status = TransactionStatus.Pending,
                    Description = $"Yêu cầu nạp tiền - {depositDto.Notes}",
                    ProofImageUrl = depositDto.ProofImageUrl,
                    CreatedDate = DateTime.UtcNow
                };

                _context._123_WalletTransactions.Add(transaction);
                await _context.SaveChangesAsync();

                // Create notification for admin
                var adminNotification = new _123_Notifications
                {
                    ReceiverId = member.Id, // In real app, find admin user
                    Message = $"Thành viên {member.FullName} đã yêu cầu nạp {depositDto.Amount:N0} VNĐ",
                    Type = NotificationType.Info,
                    LinkUrl = $"/admin/wallet/approve/{transaction.Id}",
                    CreatedDate = DateTime.UtcNow
                };

                _context._123_Notifications.Add(adminNotification);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Yêu cầu nạp tiền đã được gửi. Vui lòng chờ admin xác nhận.",
                    TransactionId = transaction.Id,
                    Reference = $"DEP{transaction.Id:000000}"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Deposit failed");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpGet("transactions")]
        public async Task<IActionResult> GetTransactions(
            [FromQuery] string? type = null,
            [FromQuery] string? status = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var member = await _context._123_Members
                    .FirstOrDefaultAsync(m => m.UserId == userId);

                if (member == null)
                {
                    return Unauthorized();
                }

                var query = _context._123_WalletTransactions
                    .Where(t => t.MemberId == member.Id)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(type) && Enum.TryParse<TransactionType>(type, out var typeEnum))
                {
                    query = query.Where(t => t.Type == typeEnum);
                }

                if (!string.IsNullOrEmpty(status) && Enum.TryParse<TransactionStatus>(status, out var statusEnum))
                {
                    query = query.Where(t => t.Status == statusEnum);
                }

                if (fromDate.HasValue)
                {
                    query = query.Where(t => t.CreatedDate >= fromDate.Value);
                }

                if (toDate.HasValue)
                {
                    query = query.Where(t => t.CreatedDate <= toDate.Value);
                }

                // Get total count
                var totalCount = await query.CountAsync();

                // Apply pagination
                var transactions = await query
                    .OrderByDescending(t => t.CreatedDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(t => new
                    {
                        t.Id,
                        t.Amount,
                        Type = t.Type.ToString(),
                        Status = t.Status.ToString(),
                        t.Description,
                        t.CreatedDate,
                        t.CompletedDate,
                        t.ProofImageUrl,
                        t.TransactionReference,
                        t.Notes
                    })
                    .ToListAsync();

                // Calculate summary
                var summary = new
                {
                    TotalDeposit = await query
                        .Where(t => t.Type == TransactionType.Deposit && t.Status == TransactionStatus.Completed)
                        .SumAsync(t => t.Amount),
                    TotalWithdrawal = await query
                        .Where(t => t.Type == TransactionType.Withdraw && t.Status == TransactionStatus.Completed)
                        .SumAsync(t => t.Amount),
                    TotalPayment = await query
                        .Where(t => t.Type == TransactionType.Payment && t.Status == TransactionStatus.Completed)
                        .SumAsync(t => t.Amount),
                    TotalReward = await query
                        .Where(t => t.Type == TransactionType.Reward && t.Status == TransactionStatus.Completed)
                        .SumAsync(t => t.Amount)
                };

                return Ok(new
                {
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                    Summary = summary,
                    CurrentBalance = member.WalletBalance,
                    Transactions = transactions
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get transactions failed");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpGet("balance")]
        public async Task<IActionResult> GetBalance()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var member = await _context._123_Members
                    .FirstOrDefaultAsync(m => m.UserId == userId);

                if (member == null)
                {
                    return Unauthorized();
                }

                return Ok(new
                {
                    Balance = member.WalletBalance,
                    Tier = member.Tier.ToString(),
                    TotalSpent = member.TotalSpent
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get balance failed");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
    }

    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Treasurer")]
    public class AdminWalletController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminWalletController> _logger;

        public AdminWalletController(ApplicationDbContext context, ILogger<AdminWalletController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("pending-deposits")]
        public async Task<IActionResult> GetPendingDeposits(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context._123_WalletTransactions
                    .Include(t => t.Member)
                    .Where(t => t.Type == TransactionType.Deposit && t.Status == TransactionStatus.Pending)
                    .AsQueryable();

                var totalCount = await query.CountAsync();

                var deposits = await query
                    .OrderByDescending(t => t.CreatedDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(t => new
                    {
                        t.Id,
                        t.Amount,
                        MemberName = t.Member.FullName,
                        MemberId = t.Member.Id,
                        t.Description,
                        t.ProofImageUrl,
                        t.CreatedDate,
                        t.Notes
                    })
                    .ToListAsync();

                return Ok(new
                {
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    Deposits = deposits
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get pending deposits failed");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPut("approve/{transactionId}")]
        public async Task<IActionResult> ApproveDeposit(int transactionId, [FromBody] ApproveDepositDto approveDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var deposit = await _context._123_WalletTransactions
                    .Include(t => t.Member)
                    .FirstOrDefaultAsync(t => t.Id == transactionId && t.Type == TransactionType.Deposit);

                if (deposit == null)
                {
                    return NotFound(new { message = "Deposit request not found" });
                }

                if (deposit.Status != TransactionStatus.Pending)
                {
                    return BadRequest(new { message = "Deposit request is not pending" });
                }

                // Update transaction
                deposit.Status = TransactionStatus.Completed;
                deposit.CompletedDate = DateTime.UtcNow;
                deposit.Notes = approveDto.Notes;

                // Update member's wallet balance
                deposit.Member.WalletBalance += deposit.Amount;

                // Create notification for member
                var notification = new _123_Notifications
                {
                    ReceiverId = deposit.MemberId,
                    Message = $"Yêu cầu nạp tiền {deposit.Amount:N0} VNĐ đã được duyệt. Số dư hiện tại: {deposit.Member.WalletBalance:N0} VNĐ",
                    Type = NotificationType.Success,
                    CreatedDate = DateTime.UtcNow
                };

                _context._123_Notifications.Add(notification);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Deposit approved successfully",
                    NewBalance = deposit.Member.WalletBalance
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Approve deposit failed for transaction {TransactionId}", transactionId);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPut("reject/{transactionId}")]
        public async Task<IActionResult> RejectDeposit(int transactionId, [FromBody] RejectDepositDto rejectDto)
        {
            try
            {
                var deposit = await _context._123_WalletTransactions
                    .Include(t => t.Member)
                    .FirstOrDefaultAsync(t => t.Id == transactionId && t.Type == TransactionType.Deposit);

                if (deposit == null)
                {
                    return NotFound(new { message = "Deposit request not found" });
                }

                if (deposit.Status != TransactionStatus.Pending)
                {
                    return BadRequest(new { message = "Deposit request is not pending" });
                }

                // Update transaction
                deposit.Status = TransactionStatus.Rejected;
                deposit.CompletedDate = DateTime.UtcNow;
                deposit.Notes = rejectDto.Reason;

                // Create notification for member
                var notification = new _123_Notifications
                {
                    ReceiverId = deposit.MemberId,
                    Message = $"Yêu cầu nạp tiền {deposit.Amount:N0} VNĐ đã bị từ chối. Lý do: {rejectDto.Reason}",
                    Type = NotificationType.Error,
                    CreatedDate = DateTime.UtcNow
                };

                _context._123_Notifications.Add(notification);

                await _context.SaveChangesAsync();

                return Ok(new { message = "Deposit rejected successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reject deposit failed for transaction {TransactionId}", transactionId);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
    }

    public class DepositRequestDto
    {
        public decimal Amount { get; set; }
        public string? ProofImageUrl { get; set; }
        public string? Notes { get; set; }
    }

    public class ApproveDepositDto
    {
        public string? Notes { get; set; }
    }

    public class RejectDepositDto
    {
        public string Reason { get; set; } = string.Empty;
    }
}