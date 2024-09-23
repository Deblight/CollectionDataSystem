using System;
using System.Threading.Tasks;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models;

namespace ApplicationLogSystem.Services
{
    public class SomeDatabaseService : ISomeDatabaseService
    {
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;
        private readonly ILogRepository _logRepository;

        public SomeDatabaseService(IErrorandWarningLoggingService errorLoggingService, IEventLoggingService eventLoggingService, ILogRepository logRepository)
        {
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
            _logRepository = logRepository;
        }

        public async Task DoSomeDatabaseWorkAsync()
        {
            try
            {
                // Udfør noget arbejde med databasen
                var logs = await _logRepository.FetchLogsFromApiAsync("https://localhost:7173/api/LogFromDatabase");

                // Log success som et event
                await _eventLoggingService.LogEventAsync(
                    title: "Somedata Was Created",
                    description: "Successfully fetched logs from the API.",
                    eventSource: "SomeDatabaseService",
                    category: Log.LogCategory.Event,
                    successStatusKey: "OK" // Eller en anden passende statuskode fra SuccessStatusCodeMap
                );
            }
            catch (Exception ex)
            {
                // Log fejlen
                await _errorLoggingService.LogErrorAsync(ex, "SomeDatabaseService");
            }
        }
    }
}
