using Microsoft.AspNetCore.SignalR;
using DomainLogSystem.Models;
using System.Threading.Tasks;
using ApplicationLogSystem.Services.ServiceModel;
using ApplicationLogSystem.Services.Interface;
namespace InfrastructureLogSystem.SignalR
{
    public class LogHub : Hub
    {
        private readonly ISystemEventPollingService _pollingService;

        // Method to send log updates to clients
        public async Task SendLogUpdate(Log log)
        {
            await Clients.All.SendAsync("ReceiveLogUpdate", log);
        }

        // Method to send system event updates to clients using SystemSignalRDTO
        public async Task SendSystemEventUpdate(SystemSignalRDTO systemEventUpdate)
        {
            Console.WriteLine($"Sending system event update: {systemEventUpdate.SystemEventId}, Type: {systemEventUpdate.Type}");
            await Clients.All.SendAsync("ReceiveSystemEventUpdate", systemEventUpdate);
        }


        // Optional: Override `OnConnectedAsync` to track connections
        public override async Task OnConnectedAsync()
        {
            Console.WriteLine($"Client connected: {Context.ConnectionId}");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            Console.WriteLine($"Client disconnected: {Context.ConnectionId}, Reason: {exception?.Message}");
            if (exception != null)
            {
                Console.WriteLine($"Exception stack trace: {exception.StackTrace}");
            }
            await base.OnDisconnectedAsync(exception);
        }

        // Test code in LogHub to simulate sending a test event update using SystemSignalRDTO
        public async Task TestSendSystemEventUpdate()
        {
            var testEvent = new SystemSignalRDTO
            {
                SystemEventId = 9999,
                Type = 1, // Assuming 1 is for Event
                ApiEndpointId = 1,
                CreatedDateLocal = DateTime.UtcNow
            };

            await Clients.All.SendAsync("ReceiveSystemEventUpdate", testEvent);
        }
        public LogHub(ISystemEventPollingService pollingService)
        {
            _pollingService = pollingService;
        }

        // Method to start polling
        public async Task StartPollingForSystemEvents()
        {
            await _pollingService.StartPollingAsync(); // Trigger the polling service when called
        }
    }
}
