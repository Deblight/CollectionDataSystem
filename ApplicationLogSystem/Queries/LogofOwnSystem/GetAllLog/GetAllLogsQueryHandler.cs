using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Queries.LogofOwnSystem.Interface;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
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
            try
            {
                var logs = await _logRepository.GetAllAsync();

                // Log hændelsen som en succes
                await _eventLoggingService.LogEventAsync(
                    title: "Get All Logs",
                    description: $"Successfully retrieved {logs?.Count() ?? 0} logs.",
                    eventSource: "GetAllLogsQueryHandler",
                    successStatusKey: "OK",
                    category: "Event"
                );

                return logs;
            }
            catch (Exception ex)
            {
                // Log fejlen og kast den videre
                await _errorLoggingService.LogErrorAsync(ex, "GetAllLogsQueryHandler");
                throw;
            }
        }
    }
}
