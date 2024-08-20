using DomainLogSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicationLogSystem.Command.LogofOwnSystem.CreateLog;

namespace ApplicationLogSystem.IRepository
{
    public interface ILogRepository
    {
        Task<int> AddAsync(Log log);
        Task<IEnumerable<Log>> GetAllAsync();
        Task<Log> GetByIdAsync(int logId);
        
        Task<IEnumerable<Log>> FetchLogsFromApiAsync(string apiUrl);

    }
}
