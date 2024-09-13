using WebBlazorLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface ISignalRService
    {
        Task InitializeSignalRConnection();
        Task StopSignalRConnection();
        void OnReceiveLogUpdate(Action<LogModel> logUpdateHandler);
    }
}
