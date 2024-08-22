using ApplicationLogSystem.IRepository;
using DomainLogSystem.Models;
using System;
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
            try
            {
                var log = await _logRepository.GetByIdAsync(query.LogId);

                if (log == null)
                {
                    // Log fejlen
                    var ex = new ArgumentException($"Log with ID {query.LogId} does not exist.");
                    await _errorLoggingService.LogErrorAsync(ex, "GetLogQueryHandler");

                    // Log eventet som mislykket
                    await _eventLoggingService.LogEventAsync(
                        title: "Get Log",
                        description: $"Failed to retrieve log with ID {query.LogId}.",
                        eventSource: "GetLogQueryHandler",
                        successStatusKey: "NotFound", // Du kan definere en passende status i SuccessStatusCodeMap
                        category: "Event"
                    );

                    throw ex;
                }

                // Log eventet som succesfuldt
                await _eventLoggingService.LogEventAsync(
                    title: "Get Log",
                    description: $"Successfully retrieved log with ID {query.LogId}.",
                    eventSource: "GetLogQueryHandler",
                    successStatusKey: "OK",
                    category: "Event"
                );

                return log;
            }
            catch (Exception ex)
            {
                // Log enhver anden fejl
                await _errorLoggingService.LogErrorAsync(ex, "GetLogQueryHandler");
                throw;
            }
        }

    }
}
