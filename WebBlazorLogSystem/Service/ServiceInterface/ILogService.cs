using WebBlazorLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface ILogService
    {
        Task<List<LogModel>> GetLogStatistics(DateTime startDate, DateTime endDate);
    }
}
