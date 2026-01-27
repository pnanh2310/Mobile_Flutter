using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace PCM.API.Hubs
{
    [Authorize]
    public class PcmHub : Hub
    {
        private readonly ILogger<PcmHub> _logger;

        public PcmHub(ILogger<PcmHub> logger)
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
                _logger.LogInformation($"User {userId} connected to SignalR hub.");
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.UserIdentifier;
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
                _logger.LogInformation($"User {userId} disconnected from SignalR hub.");
            }
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendNotification(string userId, string message, string type)
        {
            await Clients.Group($"user_{userId}").SendAsync("ReceiveNotification", new
            {
                Message = message,
                Type = type,
                Timestamp = DateTime.UtcNow
            });
        }

        public async Task UpdateMatchScore(int matchId, int score1, int score2)
        {
            await Clients.All.SendAsync("UpdateMatchScore", new
            {
                MatchId = matchId,
                Score1 = score1,
                Score2 = score2,
                Timestamp = DateTime.UtcNow
            });
        }

        public async Task UpdateCalendar(int courtId, DateTime startTime, DateTime endTime, string status)
        {
            await Clients.All.SendAsync("UpdateCalendar", new
            {
                CourtId = courtId,
                StartTime = startTime,
                EndTime = endTime,
                Status = status,
                Timestamp = DateTime.UtcNow
            });
        }
    }
}