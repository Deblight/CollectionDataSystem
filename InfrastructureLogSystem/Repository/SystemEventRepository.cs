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
            return await _context.SystemEvents
                .Include(se => se.ApiEndpoint) // Inkluderer relateret SystemConnector-data
                .ToListAsync();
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


        public async Task<IEnumerable<SystemEvent>> GetEventsByTimeRangeAsync(DateTime start, DateTime end, int? apiEndpointId = null)
        {
            var query = _context.SystemEvents
                          .Where(e => e.CreatedDateLocal >= start && e.CreatedDateLocal <= end);

            if (apiEndpointId.HasValue)
                query = query.Where(e => e.ApiEndpointId == apiEndpointId.Value);

            return await query.ToListAsync();
        }

        public async Task<List<SystemSignalRDTO>> GetEventsByIntervalAsync(
            DateTime startTime,
            DateTime endTime,
            int? apiEndpointId = null)
        {
            // Query the events within the specified time range
            var query = _context.SystemEvents
                .Where(e => e.CreatedDateLocal >= startTime && e.CreatedDateLocal <= endTime);

            // Filter by ApiEndpointId if specified
            if (apiEndpointId.HasValue)
            {
                query = query.Where(e => e.ApiEndpointId == apiEndpointId.Value);
            }

            // Select events directly as SystemSignalRDTO objects, including SystemEventId
            return await query
                .OrderBy(e => e.CreatedDateLocal)
                .Select(e => new SystemSignalRDTO
                {
                    SystemEventId = e.SystemEventId, // Inkluder SystemEventId
                    Type = (int)e.Type,
                    ApiEndpointId = e.ApiEndpointId,
                    CreatedDateLocal = e.CreatedDateLocal,
                    SystemConnectorName = e.ApiEndpoint.Name
                })
                .ToListAsync();
        }




    }
}
