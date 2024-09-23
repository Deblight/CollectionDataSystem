using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Queries.LogofOwnSystem.Interface;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using ApplicationLogSystem.Services.Interface;

namespace ApplicationLogSystem.Queries.LogofOwnSystem.GetAllLog
{
    public class GetAllLogsQueryHandler : IGetAllLogsQueryHandler<IEnumerable<Log>>
    {
        private readonly ILogRepository _logRepository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        public GetAllLogsQueryHandler(
            ILogRepository logRepository,
            IErrorandWarningLoggingService errorLoggingService,
            IEventLoggingService eventLoggingService)
        {
            _logRepository = logRepository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public async Task<IEnumerable<Log>> HandleAsync()
        {
            // Start tidstagningen for at måle responstiden
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var logs = await _logRepository.GetAllAsync();

                // Stop tidstagningen og beregn responstiden
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                // Log hændelsen som en succes med responstid
                await _eventLoggingService.LogEventAsync(
                    title: "Get All Logs",
                    description: $"Successfully retrieved {logs?.Count() ?? 0} logs.",
                    eventSource: "GetAllLogsQueryHandler",
                    successStatusKey: "OK",
                    category: Log.LogCategory.Event,
                    responseTime: responseTime
                );

                return logs;
            }
            catch (Exception ex)
            {
                // Stop tidstagningen i tilfælde af en fejl
                stopwatch.Stop();

                // Log fejlen og kast den videre
                await _errorLoggingService.LogErrorAsync(ex, "GetAllLogsQueryHandler", stopwatch.Elapsed.TotalMilliseconds);
                throw;
            }
        }
    }
}
