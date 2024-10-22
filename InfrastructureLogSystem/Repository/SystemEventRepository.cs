using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using InfrastructureLogSystem.DataContext;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InfrastructureLogSystem.Repository
{
    public class SystemEventRepository : ISystemEventRepository
    {
        private readonly DBContextModels _context;

        public SystemEventRepository(DBContextModels context)
        {
            _context = context;
        }
        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _context.Set<SystemEvent>().AnyAsync(e => e.Id == id);
        }
        public async Task AddAsync(SystemEvent systemEvent)
        {
            await _context.SystemEvents.AddAsync(systemEvent);
            await _context.SaveChangesAsync();
        }
        public async Task<SystemEvent> GetLatestEventByApiEndpointIdAsync(int apiEndpointId)
        {
            return await _context.SystemEvents
                .Where(e => e.ApiEndpointId == apiEndpointId)
                .OrderByDescending(e => e.CreatedDate)
                .FirstOrDefaultAsync();
        }

        public async Task<SystemEvent> GetByIdAsync(int systemEventId)
        {
            return await _context.SystemEvents.FindAsync(systemEventId);
        }

        public async Task<List<SystemEvent>> GetAllAsync()
        {
            return await _context.SystemEvents.ToListAsync();
        }

        public async Task UpdateAsync(SystemEvent systemEvent)
        {
            _context.SystemEvents.Update(systemEvent);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(SystemEvent systemEvent)
        {
            _context.SystemEvents.Remove(systemEvent);
            await _context.SaveChangesAsync();
        }
        public async Task AddRangeAsync(IEnumerable<SystemEvent> events)
        {
            await _context.SystemEvents.AddRangeAsync(events);
            await _context.SaveChangesAsync();
        }

    
        public async Task<DateTime?> GetLatestCreatedDateAsync(int systemConnectorId)
        {
            return await _context.SystemEvents
                .Where(e => e.ApiEndpointId == systemConnectorId)
                .OrderByDescending(e => e.CreatedDate)
                .Select(e => (DateTime?)e.CreatedDate)
                .FirstOrDefaultAsync();
        }
        public async Task<SystemSignalRDTO> GetLatestSystemEventAsync()
        {
            return await _context.SystemEvents
                .OrderByDescending(e => e.SystemEventId)
                .Select(e => new SystemSignalRDTO
                {
                    SystemEventId = e.SystemEventId,
                    Type = (int)e.Type,
                    ApiEndpointId = e.ApiEndpointId,
                    CreatedDateLocal = e.CreatedDateLocal
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<SystemSignalRDTO>> GetSystemEventsSinceIdAsync(int lastSystemEventId, DateTime startDate, DateTime endDate)
        {
            // Ensure we're filtering events after the given SystemEventId and within the time range
            var query = _context.SystemEvents
                .Where(e => e.SystemEventId > lastSystemEventId); // Filter by SystemEventId

            // Apply time range filtering for the interval, focusing on CreatedDateLocal
            query = query.Where(e => e.CreatedDateLocal >= startDate && e.CreatedDateLocal <= endDate);

            // Fetch and order events based on SystemEventId
            var result = await query
                .OrderBy(e => e.SystemEventId)
                .Select(e => new SystemSignalRDTO
                {
                    SystemEventId = e.SystemEventId,
                    Type = (int)e.Type,
                    ApiEndpointId = e.ApiEndpointId,
                    CreatedDateLocal = e.CreatedDateLocal
                })
                .ToListAsync();

            Console.WriteLine($"Fetched {result.Count} events between {startDate} and {endDate}.");
            return result;
        }



        public async Task<List<SystemSignalRDTO>> GetEventsByPeriodAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.SystemEvents
                .Where(e => e.CreatedDateLocal >= startDate && e.CreatedDateLocal <= endDate)
                .OrderBy(e => e.CreatedDateLocal)
                .Select(e => new SystemSignalRDTO
                {
                    SystemEventId = e.SystemEventId,
                    Type = (int)e.Type,
                    ApiEndpointId = e.ApiEndpointId,
                    CreatedDateLocal = e.CreatedDateLocal
                })
                .ToListAsync();
        }




    }
}
