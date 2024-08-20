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
        private readonly IErrorLoggingService _errorLoggingService;

        public GetLogQueryHandler(ILogRepository logRepository, IErrorLoggingService errorLoggingService)
        {
            _logRepository = logRepository;
            _errorLoggingService = errorLoggingService;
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
                    throw ex;
                }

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
