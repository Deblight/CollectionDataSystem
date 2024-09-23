using WebBlazorLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface ISystemEventService
    {
        Task<List<SystemEventWeb>> GetSystemEvents(DateTime startDate, DateTime endDate);
    }
}
