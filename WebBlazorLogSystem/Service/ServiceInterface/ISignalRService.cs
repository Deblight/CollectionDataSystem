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

        event Func<SystemSignalRDTOUI, Task> OnReceiveSystemEventUpdate;

        // Eksisterende signatur:
        Task StartLiveUpdatesAsync(int intervalMinutes);

        // Ny overload, hvor du kan sende en valgfri apiEndpointId
        Task StartLiveUpdatesAsync(int intervalMinutes, int? apiEndpointId);
    }
}
