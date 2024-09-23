using ApplicationLogSystem.IRepository;
using DomainLogSystem.Models;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using ApplicationLogSystem.Queries.LogofOwnSystem.Interface;
using ApplicationLogSystem.Services.Interface;

namespace ApplicationLogSystem.Queries.LogofOwnSystem.GetLog
{
    public class GetLogQueryHandler : IGetLogQueryHandler<GetLogQuery, Log>
    {
        private readonly ILogRepository _logRepository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        public GetLogQueryHandler(
            ILogRepository logRepository,
            IErrorandWarningLoggingService errorLoggingService,
            IEventLoggingService eventLoggingService)
        {
            _logRepository = logRepository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public async Task<Log> HandleAsync(GetLogQuery query)
        {
            // Start tidstagningen for at måle responstiden
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var log = await _logRepository.GetByIdAsync(query.LogId);

                // Stop tidstagningen og beregn responstiden
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                if (log == null)
                {
                    // Log fejlen
                    var ex = new ArgumentException($"Log with ID {query.LogId} does not exist.");
                    await _errorLoggingService.LogErrorAsync(ex, "GetLogQueryHandler");

                    // Log eventet som mislykket med responstid
                    await _eventLoggingService.LogEventAsync(
                        title: "Get Log",
                        description: $"Failed to retrieve log with ID {query.LogId}.",
                        eventSource: "GetLogQueryHandler",
                        successStatusKey: "NotFound", // Du kan definere en passende status i SuccessStatusCodeMap
                        category: Log.LogCategory.Event,
                        responseTime: responseTime
                    );

                    throw ex;
                }

                // Log eventet som succesfuldt med responstid
                await _eventLoggingService.LogEventAsync(
                    title: "Get Log",
                    description: $"Successfully retrieved log with ID {query.LogId}.",
                    eventSource: "GetLogQueryHandler",
                    successStatusKey: "OK",
                    category: Log.LogCategory.Event,
                    responseTime: responseTime
                );

                return log;
            }
            catch (Exception ex)
            {
                // Stop tidstagningen i tilfælde af en fejl
                stopwatch.Stop();

                // Log enhver anden fejl
                await _errorLoggingService.LogErrorAsync(ex, "GetLogQueryHandler", stopwatch.Elapsed.TotalMilliseconds);
                throw;
            }
        }
    }
}
