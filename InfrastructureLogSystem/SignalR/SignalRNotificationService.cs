using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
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

        public async Task NotifySystemEventDTOAsync(SystemSignalRDTO systemEventUpdate)
        {
            if (!LogHub.HasActiveClients())
            {
                Console.WriteLine("No active clients. Skipping SignalR notification.");
                return;
            }

            await _logHubContext.Clients.All.SendAsync("ReceiveSystemEventDTOUpdate", systemEventUpdate);
        }
    }

}
