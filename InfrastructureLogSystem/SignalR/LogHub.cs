using Microsoft.AspNetCore.SignalR;
using ApplicationLogSystem.Services.ServiceModel;
using ApplicationLogSystem.Services.Interface;
using System.Threading.Tasks;

namespace InfrastructureLogSystem.SignalR
{
    public class LogHub : Hub
    {
        private readonly ISystemEventPollingService _pollingService;

        // Constructor now only depends on polling service
        public LogHub(ISystemEventPollingService pollingService)
        {
            _pollingService = pollingService;
        }

        // Method to send historical data to the client
        public async Task FetchHistoricalData(DateTime startDate, DateTime endDate)
        {
            var historicalEvents = await _pollingService.FetchHistoricalDataAsync(startDate, endDate);
            if (historicalEvents == null || !historicalEvents.Any())
            {
                Console.WriteLine("No historical events found.");
                return;
            }

            await Clients.Caller.SendAsync("ReceiveHistoricalData", historicalEvents);
        }


        // Start polling for live updates
        public async Task StartPollingForSystemEvents()
        {
            await _pollingService.StartPollingAsync();
        }

        // Send real-time updates
        public async Task SendSystemEventUpdate(SystemSignalRDTO systemEventUpdate)
        {
            await Clients.All.SendAsync("ReceiveSystemEventUpdate", systemEventUpdate);
        }
    }
}
