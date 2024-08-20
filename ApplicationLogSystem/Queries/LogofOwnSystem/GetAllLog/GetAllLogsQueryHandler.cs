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
        private readonly IErrorLoggingService _errorLoggingService;

        public GetAllLogsQueryHandler(ILogRepository logRepository, IErrorLoggingService errorLoggingService)
        {
            _logRepository = logRepository;
            _errorLoggingService = errorLoggingService;
        }

        public async Task<IEnumerable<Log>> HandleAsync()
        {
            try
            {
                return await _logRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                _errorLoggingService.LogErrorAsync(ex, "GetAllLogsQueryHandler").Wait();
                throw;
            }
        }
    }
}
