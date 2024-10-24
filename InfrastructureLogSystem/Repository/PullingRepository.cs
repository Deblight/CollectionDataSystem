using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.ServiceModel;
using InfrastructureLogSystem.DataContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLogSystem.Repository
{
    public class PullingRepository : IPullingRepository
    {
        private readonly DBContextModels _context;

        public PullingRepository(DBContextModels context)
        {
            _context = context;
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
