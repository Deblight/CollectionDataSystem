using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationLogSystem.Services;
using ApplicationLogSystem.Services.ServiceModel;
namespace ApplicationLogSystem.Services.Interface
{
    public interface ISystemEventPollingService
    {
        Task<List<SystemSignalRDTO>> FetchHistoricalDataAsync(DateTime startDate, DateTime endDate);  // Ensure return type matches the implementation
        Task StartPollingAsync();
    }
}
