using WebBlazorLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface ISignalRService
    {
        Task<bool> InitializeSignalRConnection();
        Task StopSignalRConnection();
        bool IsConnected { get; }
        void OnReceiveLogUpdate(Action<LogModel> logUpdateHandler);
        void OnReceiveSystemEventUpdate(Action<SystemEventWeb> eventUpdateHandler);
    }

}
