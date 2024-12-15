using ApplicationLogSystem.Services.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.Interface
{
    public interface ISystemEventServiceApplication
    {
        Task<List<SystemSignalRDTO>> GetHistoricalEventsAsync(
         DateTime startDate,
         DateTime endDate,
         int intervalMinutes,
         int? apiEndpointId = null);



      Task SendLiveEventUpdatesAsync(
     DateTime startDate,
     int intervalMinutes,
     int? apiEndpointId = null);



    }
}
