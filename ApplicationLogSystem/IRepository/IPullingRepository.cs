using ApplicationLogSystem.Services.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.IRepository
{
    public interface IPullingRepository
    {
        Task<List<SystemSignalRDTO>> GetSystemEventsSinceIdAsync(int lastSystemEventId, DateTime startDate, DateTime endDate);
        Task<List<SystemSignalRDTO>> GetEventsByPeriodAsync(DateTime startDate, DateTime endDate);
    }
}
