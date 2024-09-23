using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Services;
using DomainLogSystem.Models;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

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


        public async Task NotifySystemEventCreatedAsync(SystemEvent systemEvent)
        {
            try
            {
                Console.WriteLine($"Sending SignalR notification for SystemEventId: {systemEvent.SystemEventId}");
                await _logHubContext.Clients.All.SendAsync("ReceiveSystemEventUpdate", systemEvent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending SignalR notification: {ex.Message}");
            }
        }




    }
}
