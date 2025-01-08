using ApplicationLogSystem.Queries.SystemEvents.SystemEventQueries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.SystemEvents.Interface
{
    public interface ISystemEventQuery
    {
        Task<SystemEventQuery> GetByIdAsync(int systemEventId);
        Task<List<SystemEventQuery>> GetAllAsync();
        Task<List<SystemEventQueryGrafData>> GetEventsByTimeRangeAsync(
            DateTime start,
            DateTime end,
            int? apiEndpointId = null,
            bool useLocalDate = false);
        Task<List<SystemEventQuery>> GetByCreatedDateRangeAsync(
    DateTime start,
    DateTime end,
    int? apiEndpointId = null);
    }
}
