using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services;
using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using InfrastructureLogSystem.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InfrastructureLogSystem.Repository
{
    public class SystemEventRepository : ISystemEventRepository
    {
        private readonly DBContextModels _context;
        private readonly ILogger<SystemEventRepository> _logger;

        public SystemEventRepository(DBContextModels context, ILogger<SystemEventRepository> logger)
        {
            _context = context;
            _logger = logger;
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
            var list = await _context.SystemEvents
                .Include(se => se.ApiEndpoint)
                .ToListAsync();

            _logger.LogInformation("GetAllAsync fetched {Count} SystemEvents from DB", list.Count);

            return list;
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

        public async Task<List<SystemEvent>> GetEventsByCreatedDateAsync(
    DateTime start,
    DateTime end,
    int? apiEndpointId = null)
        {
            // Start med at filtrere på CreatedDate
            IQueryable<SystemEvent> query = _context.SystemEvents
                .Include(se => se.ApiEndpoint)
                .Where(e => e.CreatedDate >= start && e.CreatedDate <= end);

            // Hvis apiEndpointId er angivet, filtrér yderligere
            if (apiEndpointId.HasValue)
            {
                query = query.Where(e => e.ApiEndpointId == apiEndpointId.Value);
            }

            return await query.ToListAsync();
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
            int intervalMinutes,
            int? apiEndpointId = null)
        {
            // Query the events inden for det specificerede tidsrum
            var query = _context.SystemEvents
                .Where(e => e.CreatedDateLocal >= startTime && e.CreatedDateLocal <= endTime);

            // Filter efter ApiEndpointId, hvis specificeret
            if (apiEndpointId.HasValue)
            {
                query = query.Where(e => e.ApiEndpointId == apiEndpointId.Value);
            }

            // Gruppér events efter interval og hændelsestype
            var groupedData = await query
                .GroupBy(e => new
                {
                    IntervalStart = new DateTime(
                        e.CreatedDateLocal.Year,
                        e.CreatedDateLocal.Month,
                        e.CreatedDateLocal.Day,
                        e.CreatedDateLocal.Hour,
                        (e.CreatedDateLocal.Minute / intervalMinutes) * intervalMinutes,
                        0),
                    Type = (int)e.Type,
                    ApiEndpointId = e.ApiEndpointId,
                    SystemConnectorName = e.ApiEndpoint.Name
                })
                .Select(g => new SystemSignalRDTO
                {
                    IntervalStart = g.Key.IntervalStart,
                    Type = g.Key.Type,
                    Count = g.Count(),
                    ApiEndpointId = g.Key.ApiEndpointId,
                    SystemConnectorName = g.Key.SystemConnectorName
                })
                .ToListAsync();

            return groupedData;
        }


        //Live service
        public async Task<List<LiveDataServiceModel>> GetLiveEventsAsync(
       DateTime startTime,
       DateTime endTime,
       int intervalMinutes,
       int? apiEndpointId = null)
        {
            _logger.LogDebug("GetLiveEventsAsync called: StartTime={StartTime}, EndTime={EndTime}, IntervalMinutes={IntervalMinutes}, ApiEndpointId={ApiEndpointId}",
                startTime, endTime, intervalMinutes, apiEndpointId);

            var query = _context.SystemEvents
                .Where(e => e.CreatedDateLocal >= startTime && e.CreatedDateLocal <= endTime);

            if (apiEndpointId.HasValue)
            {
                query = query.Where(e => e.ApiEndpointId == apiEndpointId.Value);
            }

            _logger.LogDebug("Query created: {Query}", query.ToQueryString());

            var groupedEvents = await query
                .GroupBy(e => new
                {
                    IntervalStart = new DateTime(
                        e.CreatedDateLocal.Year,
                        e.CreatedDateLocal.Month,
                        e.CreatedDateLocal.Day,
                        e.CreatedDateLocal.Hour,
                        (e.CreatedDateLocal.Minute / intervalMinutes) * intervalMinutes,
                        0),
                    Type = (int)e.Type,
                    e.ApiEndpointId,
                    e.SystemConnectorName
                })
                .Select(g => new LiveDataServiceModel
                {
                    IntervalStart = g.Key.IntervalStart,
                    Type = g.Key.Type,
                    Count = g.Count(),
                    ApiEndpointId = g.Key.ApiEndpointId,
                    SystemConnectorName = g.Key.SystemConnectorName
                })
                .ToListAsync();

            // Log grouped data
            _logger.LogDebug("Grouped events: {GroupedEvents}",
                string.Join(", ", groupedEvents.Select(e => $"{e.IntervalStart}-{e.Type}-{e.Count}")));

            return groupedEvents;
        }





        public async Task<List<SystemEvent>> GetEventsAsync(
     DateTime startTime,
     DateTime endTime,
     bool useCreatedDateLocal, // True = CreatedDateLocal, False = CreatedDate
     int? apiEndpointId = null)
        {
            IQueryable<SystemEvent> query = _context.SystemEvents;

            if (useCreatedDateLocal)
            {
                query = query.Where(e => e.CreatedDateLocal >= startTime && e.CreatedDateLocal <= endTime);
            }
            else
            {
                query = query.Where(e => e.CreatedDate >= startTime && e.CreatedDate <= endTime);
            }

            if (apiEndpointId.HasValue)
            {
                query = query.Where(e => e.ApiEndpointId == apiEndpointId.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<List<ApiEndpoint>> GetApiEndpointsAsync()
        {
            return await _context.SystemEvents
                .Select(e => new ApiEndpoint
                {
                    ApiEndpointId = e.ApiEndpointId,
                    SystemConnectorName = e.SystemConnectorName // Sørg for, at dette felt findes i SystemEvents
                })
                .Distinct()
                .ToListAsync();
        }





    }
}

