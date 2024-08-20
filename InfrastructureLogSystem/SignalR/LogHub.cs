using Microsoft.AspNetCore.SignalR;
using DomainLogSystem.Models;
using System.Threading.Tasks;

namespace InfrastructureLogSystem.SignalR
{
    public class LogHub : Hub
    {
        // Method to send updates to clients
        public async Task SendLogUpdate(Log log)
        {
            await Clients.All.SendAsync("ReceiveLogUpdate", log);
        }
    }
}
