using ApplicationLogSystem.Services.ServiceModel;
using WebBlazorLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface IPullingService
    {
        Task StartPollingAsync();
        Task<List<SystemSignalRDTO>> GetEventsByPeriodAsync(DateTime startDate, DateTime endDate);
    }
}
