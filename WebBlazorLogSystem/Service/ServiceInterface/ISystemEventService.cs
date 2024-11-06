using WebBlazorLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface ISystemEventService
    {
        Task<List<SystemEventWeb>> GetSystemEvents(DateTime startDate, DateTime endDate);
        Task<List<SystemSignalRDTOUI>> GetHistoricalEventsAsync(DateTime endTime, int intervalMinutes, int? apiEndpointId = null);
        Task<List<SystemEventWeb>> GetGraphDataByTimeRangeAsync(DateTime startTime, DateTime endTime, int? apiEndpointId = null, bool useLocalDate = false);
    }
}
