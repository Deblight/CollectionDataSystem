using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;

public interface ISystemEventRepository
{
    Task AddAsync(SystemEvent systemEvent);
    Task<SystemEvent> GetByIdAsync(int systemEventId);
    Task<List<SystemEvent>> GetAllAsync();
    Task UpdateAsync(SystemEvent systemEvent);
    Task DeleteAsync(SystemEvent systemEvent);
    Task AddRangeAsync(IEnumerable<SystemEvent> events);
    Task<bool> ExistsByIdAsync(int id);
    Task<DateTime?> GetLatestCreatedDateAsync(int systemConnectorId);
    Task<SystemEvent> GetLatestEventByApiEndpointIdAsync(int apiEndpointId);
    Task<SystemSignalRDTO> GetLatestSystemEventAsync();

    // Tilføj denne metode
    Task<List<SystemSignalRDTO>> GetSystemEventsSinceIdAsync(int lastSystemEventId, DateTime startDate, DateTime endDate);
    Task<List<SystemSignalRDTO>> GetEventsByPeriodAsync(DateTime startDate, DateTime endDate);

}

