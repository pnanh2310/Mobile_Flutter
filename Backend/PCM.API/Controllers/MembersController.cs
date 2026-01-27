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
    public class MembersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MembersController> _logger;

        public MembersController(ApplicationDbContext context, ILogger<MembersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetMembers(
            [FromQuery] string? search = null,
            [FromQuery] string? tier = null,
            [FromQuery] bool? isActive = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context._123_Members
                    .Include(m => m.User)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(m =>
                        m.FullName.Contains(search) ||
                        m.User.UserName.Contains(search) ||
                        m.User.Email.Contains(search) ||
                        m.PhoneNumber.Contains(search));
                }

                if (!string.IsNullOrEmpty(tier) && Enum.TryParse<MemberTier>(tier, out var tierEnum))
                {
                    query = query.Where(m => m.Tier == tierEnum);
                }

                if (isActive.HasValue)
                {
                    query = query.Where(m => m.IsActive == isActive.Value);
                }

                // Get total count for pagination
                var totalCount = await query.CountAsync();

                // Apply pagination
                var members = await query
                    .OrderByDescending(m => m.JoinDate)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(m => new
                    {
                        m.Id,
                        m.FullName,
                        m.User.UserName,
                        m.User.Email,
                        m.PhoneNumber,
                        m.JoinDate,
                        m.RankLevel,
                        m.WalletBalance,
                        Tier = m.Tier.ToString(),
                        m.IsActive,
                        m.AvatarUrl
                    })
                    .ToListAsync();

                return Ok(new
                {
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                    Members = members
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get members failed");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpGet("{id}/profile")]
        public async Task<IActionResult> GetMemberProfile(int id)
        {
            try
            {
                var member = await _context._123_Members
                    .Include(m => m.User)
                    .Include(m => m.Bookings)
                        .ThenInclude(b => b.Court)
                    .Include(m => m.Transactions)
                    .Include(m => m.TournamentParticipants)
                        .ThenInclude(tp => tp.Tournament)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (member == null)
                {
                    return NotFound(new { message = "Member not found" });
                }

                // Get recent bookings (last 10)
                var recentBookings = member.Bookings
                    .OrderByDescending(b => b.StartTime)
                    .Take(10)
                    .Select(b => new
                    {
                        b.Id,
                        CourtName = b.Court.Name,
                        b.StartTime,
                        b.EndTime,
                        b.TotalPrice,
                        Status = b.Status.ToString()
                    });

                // Get recent transactions (last 10)
                var recentTransactions = member.Transactions
                    .OrderByDescending(t => t.CreatedDate)
                    .Take(10)
                    .Select(t => new
                    {
                        t.Id,
                        t.Amount,
                        Type = t.Type.ToString(),
                        Status = t.Status.ToString(),
                        t.Description,
                        t.CreatedDate
                    });

                // Get tournament history
                var tournaments = member.TournamentParticipants
                    .Select(tp => new
                    {
                        TournamentId = tp.Tournament.Id,
                        TournamentName = tp.Tournament.Name,
                        tp.Tournament.StartDate,
                        tp.Tournament.EndDate,
                        tp.HasPaid,
                        tp.Wins,
                        tp.Losses,
                        tp.Points,
                        tp.Rank
                    });

                // Get rank history (you might want to store this separately)
                var rankHistory = new List<object>
                {
                    new { Date = DateTime.UtcNow.AddDays(-30), Rank = 980.0 },
                    new { Date = DateTime.UtcNow.AddDays(-15), Rank = 1005.0 },
                    new { Date = DateTime.UtcNow, Rank = member.RankLevel }
                };

                return Ok(new
                {
                    Profile = new
                    {
                        member.Id,
                        member.FullName,
                        member.User.UserName,
                        member.User.Email,
                        member.PhoneNumber,
                        member.JoinDate,
                        member.RankLevel,
                        member.WalletBalance,
                        Tier = member.Tier.ToString(),
                        member.TotalSpent,
                        member.IsActive,
                        member.AvatarUrl,
                        member.DateOfBirth,
                        member.Gender
                    },
                    RecentBookings = recentBookings,
                    RecentTransactions = recentTransactions,
                    Tournaments = tournaments,
                    RankHistory = rankHistory,
                    Statistics = new
                    {
                        TotalBookings = member.Bookings.Count,
                        TotalSpent = member.TotalSpent,
                        TournamentsJoined = member.TournamentParticipants.Count,
                        TournamentsWon = member.TournamentParticipants.Count(tp => tp.Rank == 1)
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get member profile failed for id {Id}", id);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateMember(int id, [FromBody] UpdateMemberDto updateDto)
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var member = await _context._123_Members.FindAsync(id);

                if (member == null)
                {
                    return NotFound(new { message = "Member not found" });
                }

                // Check if user is updating their own profile or is admin
                var user = await _context.Users.FindAsync(userId);
                var isAdmin = User.IsInRole("Admin");
                var isOwnProfile = member.UserId == userId;

                if (!isAdmin && !isOwnProfile)
                {
                    return Forbid();
                }

                // Update fields
                if (!string.IsNullOrEmpty(updateDto.FullName))
                {
                    member.FullName = updateDto.FullName;
                }

                if (!string.IsNullOrEmpty(updateDto.PhoneNumber))
                {
                    member.PhoneNumber = updateDto.PhoneNumber;
                }

                if (updateDto.DateOfBirth.HasValue)
                {
                    member.DateOfBirth = updateDto.DateOfBirth;
                }

                if (!string.IsNullOrEmpty(updateDto.Gender))
                {
                    member.Gender = updateDto.Gender;
                }

                if (!string.IsNullOrEmpty(updateDto.AvatarUrl))
                {
                    member.AvatarUrl = updateDto.AvatarUrl;
                }

                member.UpdatedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Profile updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update member failed for id {Id}", id);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPost("{id}/update-tier")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateMemberTier(int id, [FromBody] UpdateTierDto tierDto)
        {
            try
            {
                var member = await _context._123_Members.FindAsync(id);
                if (member == null)
                {
                    return NotFound(new { message = "Member not found" });
                }

                if (Enum.TryParse<MemberTier>(tierDto.Tier, out var newTier))
                {
                    member.Tier = newTier;
                    await _context.SaveChangesAsync();

                    return Ok(new { message = "Tier updated successfully" });
                }

                return BadRequest(new { message = "Invalid tier value" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update member tier failed for id {Id}", id);
                return StatusCode(500, new { message = "Internal server error" });
            }
        }
    }

    public class UpdateMemberDto
    {
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? AvatarUrl { get; set; }
    }

    public class UpdateTierDto
    {
        public string Tier { get; set; } = string.Empty;
    }
}