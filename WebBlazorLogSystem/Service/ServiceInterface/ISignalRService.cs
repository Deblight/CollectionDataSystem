using ApplicationLogSystem.Services.ServiceModel;
using WebBlazorLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface ISignalRService
    {
        Task<bool> InitializeSignalRConnection();
        Task StopSignalRConnection();
        bool IsConnected { get; }

        // Update event type to use SystemSignalRDTOUI
        event Func<SystemSignalRDTOUI, Task> OnReceiveSystemEventUpdate;
    }
}
