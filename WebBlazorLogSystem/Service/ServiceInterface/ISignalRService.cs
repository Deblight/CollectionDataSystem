using WebBlazorLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface ISignalRService
    {
        Task<bool> InitializeSignalRConnection();
        Task StopSignalRConnection();
        bool IsConnected { get; }
        //void OnReceiveLogUpdate(Action<LogModel> logUpdateHandler);
        // Opdater denne til at bruge SystemSignalRDTOUI
        void OnReceiveSystemEventUpdate(Action<SystemSignalRDTOUI> eventUpdateHandler);
        Task RequestHistoricalData(DateTime startDate, DateTime endDate);
        void OnReceiveHistoricalData(Action<List<SystemSignalRDTOUI>> historicalDataHandler);

    }


}
