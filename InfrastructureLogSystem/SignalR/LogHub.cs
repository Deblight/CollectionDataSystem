using Microsoft.AspNetCore.SignalR;
using DomainLogSystem.Models;
using System.Threading.Tasks;
using ApplicationLogSystem.Services.ServiceModel;
using System.Text.Json;
using ApplicationLogSystem.Services.Interface;
using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;

namespace InfrastructureLogSystem.SignalR
{
    public class LogHub : Hub
    {
        private readonly ILogger<LogHub> _logger;
        private static readonly ConcurrentDictionary<string, int> ActiveClients = new();
        private readonly ILiveEventService _liveEventService;

        public LogHub(ILiveEventService liveEventService, ILogger<LogHub> logger)
        {
            _liveEventService = liveEventService;
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            ActiveClients.TryAdd(Context.ConnectionId, 1);
            Console.WriteLine($"Client connected: {Context.ConnectionId}");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            ActiveClients.TryRemove(Context.ConnectionId, out _);
            Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
            await base.OnDisconnectedAsync(exception);
        }

        public static bool HasActiveClients() => ActiveClients.Count > 0;

        public async Task RequestLiveUpdates(int intervalMinutes)
        {
            Console.WriteLine($"Client {Context.ConnectionId} requested live updates every {intervalMinutes} minutes.");

            _logger.LogInformation("RequestLiveUpdates called by Client={ClientId} with IntervalMinutes={IntervalMinutes}",
                Context.ConnectionId, intervalMinutes);

            await _liveEventService.StartLiveUpdatesAsync(intervalMinutes);
        }

    }

}
