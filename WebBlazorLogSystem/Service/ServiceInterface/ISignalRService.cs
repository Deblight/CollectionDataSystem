using ApplicationLogSystem.Services.ServiceModel;
using System;
using System.Threading.Tasks;
using WebBlazorLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface ISignalRService
    {
        Task<bool> InitializeSignalRConnection();
        Task StopSignalRConnection();
        bool IsConnected { get; }

        // Eventet bruger nu SystemSignalRDTO
        event Func<SystemSignalRDTOUI, Task> OnReceiveSystemEventUpdate;

        Task StartLiveUpdatesAsync(int intervalMinutes);
    }
}
