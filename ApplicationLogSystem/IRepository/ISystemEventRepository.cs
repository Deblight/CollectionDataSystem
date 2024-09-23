using DomainLogSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApplicationLogSystem.IRepository
{
    public interface ISystemEventRepository
    {
        Task AddAsync(SystemEvent systemEvent);
        Task<SystemEvent> GetByIdAsync(int systemEventId);
        Task<List<SystemEvent>> GetAllAsync();
        Task UpdateAsync(SystemEvent systemEvent);
        Task DeleteAsync(SystemEvent systemEvent);
        Task AddRangeAsync(IEnumerable<SystemEvent> events); // Add this method to add multiple events
        Task<bool> ExistsByIdAsync(int id);

        Task<DateTime?> GetLatestCreatedDateAsync(int systemConnectorId);

        Task<SystemEvent> GetLatestEventByApiEndpointIdAsync(int apiEndpointId);
    }
}
