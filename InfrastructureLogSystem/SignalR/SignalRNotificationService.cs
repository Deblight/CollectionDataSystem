using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Services;
using DomainLogSystem.Models;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using ApplicationLogSystem.Services.ServiceModel;
namespace InfrastructureLogSystem.SignalR
{
    public class SignalRNotificationService : INotificationService
    {
        private readonly IHubContext<LogHub> _logHubContext;

        public SignalRNotificationService(IHubContext<LogHub> logHubContext)
        {
            _logHubContext = logHubContext;
        }

        public async Task NotifyLogCreatedAsync(Log log)
        {
            await _logHubContext.Clients.All.SendAsync("ReceiveLogUpdate", log);
        }

        // Update this method to use SystemSignalRDTO
        public async Task NotifySystemEventCreatedAsync(SystemSignalRDTO systemEventUpdate)
        {
            try
            {
                Console.WriteLine($"Sending SignalR notification for SystemEventId: {systemEventUpdate.SystemEventId}");
                // Send the DTO via SignalR
                await _logHubContext.Clients.All.SendAsync("ReceiveSystemEventUpdate", systemEventUpdate);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending SignalR notification: {ex.Message}");
            }
        }
    }
}
