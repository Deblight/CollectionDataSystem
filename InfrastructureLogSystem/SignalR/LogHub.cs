using Microsoft.AspNetCore.SignalR;
using DomainLogSystem.Models;
using System.Threading.Tasks;
using ApplicationLogSystem.Services.ServiceModel;

namespace InfrastructureLogSystem.SignalR
{
    public class LogHub : Hub
    {
        // Method to send updates to clients
        public async Task SendLogUpdate(Log log)
        {
            await Clients.All.SendAsync("ReceiveLogUpdate", log);
        }

        // Original method to send SystemEvent updates
        public async Task SendSystemEventUpdate(SystemEvent systemEvent)
        {
            await Clients.All.SendAsync("ReceiveSystemEventUpdate", systemEvent);
        }

        // Method to send SystemEvent updates with SystemSignalRDTO
        public async Task SendSystemEventDTOUpdate(SystemSignalRDTO systemEventUpdate)
        {
            await Clients.All.SendAsync("ReceiveSystemEventDTOUpdate", systemEventUpdate);  // Renamed client method for clarity
        }

        // Optional: Override OnConnectedAsync to track connections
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

        // Test code in LogHub to simulate sending an update
        public async Task TestSendSystemEventUpdate()
        {
            var testEvent = new SystemEvent
            {
                SystemEventId = 9999,
                Title = "Test Event",
                CreatedDate = DateTime.UtcNow,
                Source = "TestSource",
                Type = SystemEvent.SystemEventCategory.Event,
                Description = "This is a test event",
                ReferenceId = 1,
                ApiEndpointId = 1
            };

            await Clients.All.SendAsync("ReceiveSystemEventUpdate", testEvent);
        }
    }
}
