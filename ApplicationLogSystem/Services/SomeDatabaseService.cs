using System;
using System;
using System.Threading.Tasks;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;

namespace ApplicationLogSystem.Services
{
    public class SomeDatabaseService : ISomeDatabaseService
    {
        private readonly IErrorLoggingService _errorLoggingService;
        private readonly ILogRepository _logRepository;

        public SomeDatabaseService(IErrorLoggingService errorLoggingService, ILogRepository logRepository)
        {
            _errorLoggingService = errorLoggingService;
            _logRepository = logRepository;
        }

        public async Task DoSomeDatabaseWorkAsync()
        {
            try
            {



                var logs = await _logRepository.FetchLogsFromApiAsync("https://localhost:7173/api/LogFromDatabase");



            }
            catch (Exception ex)
            {
                // Log fejlen
                await _errorLoggingService.LogErrorAsync(ex, "SomeDatabaseService");
            }
        }

    }
}
