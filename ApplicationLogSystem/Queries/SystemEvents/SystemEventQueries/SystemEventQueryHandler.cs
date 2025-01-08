using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Queries.SystemEvents.Interface;
using DomainLogSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.SystemEvents.SystemEventQueries
{
    public class SystemEventQueryHandler : ISystemEventQuery
    {
        private readonly ISystemEventRepository _repository;

        public SystemEventQueryHandler(ISystemEventRepository repository)
        {
            _repository = repository;
        }

        // Get a specific SystemEvent by ID
        public async Task<SystemEventQuery> GetByIdAsync(int systemEventId)
        {
            var systemEvent = await _repository.GetByIdAsync(systemEventId);
            if (systemEvent == null)
            {
                return null;
            }

            return new SystemEventQuery
            {
                SystemEventId = systemEvent.SystemEventId,
                Id = systemEvent.Id, // Include DanId
                Type = systemEvent.Type,
                CreatedDate = systemEvent.CreatedDate, // UTC Date
                CreatedDateLocal = systemEvent.CreatedDateLocal, // Local Date
                Title = systemEvent.Title,
                Description = systemEvent.Description,
                Source = systemEvent.Source,
                ReferenceId = systemEvent.ReferenceId,
                ApiEndpointId = systemEvent.ApiEndpointId
            };
        }

        // Get all SystemEvents
        public async Task<List<SystemEventQuery>> GetAllAsync()
        {
            var systemEvents = await _repository.GetAllAsync();
            return systemEvents.Select(systemEvent => new SystemEventQuery
            {
                SystemEventId = systemEvent.SystemEventId,
                Id = systemEvent.Id,
                Type = systemEvent.Type,
                CreatedDate = systemEvent.CreatedDate,
                CreatedDateLocal = systemEvent.CreatedDateLocal,
                Title = systemEvent.Title,
                Description = systemEvent.Description,
                Source = systemEvent.Source,
                ReferenceId = systemEvent.ReferenceId,
                ApiEndpointId = systemEvent.ApiEndpointId,
                SystemConnectorName = systemEvent.ApiEndpoint?.Name ?? "Unknown" // Standardværdi, hvis ApiEndpoint er null
            }).ToList();
        }



        public async Task<List<SystemEventQueryGrafData>> GetEventsByTimeRangeAsync(
     DateTime start,
     DateTime end,
     int? apiEndpointId = null,
     bool useLocalDate = false) // Ny parameter
        {
            var systemEvents = await _repository.GetEventsByTimeRangeAsync(start, end, apiEndpointId);

            return systemEvents
                .Where(e => e.Title != null && e.Description != null && e.Source != null) // Filtrér events med `null`-felter væk
                .Where(e => useLocalDate ? e.CreatedDateLocal >= start && e.CreatedDateLocal <= end : e.CreatedDate >= start && e.CreatedDate <= end) // Filtrer efter den ønskede dato
                .Select(systemEvent => new SystemEventQueryGrafData
                {
                    SystemEventId = systemEvent.SystemEventId,
                    Type = systemEvent.Type,
                    CreatedDateLocal = systemEvent.CreatedDateLocal,
                    ApiEndpointId = systemEvent.ApiEndpointId,
                    SystemConnectorName = systemEvent.ApiEndpoint?.Name // Udfyld `SystemConnectorName`, hvis det er tilgængeligt
                })
                .ToList();
        }


        public async Task<List<SystemEventQuery>> GetByCreatedDateRangeAsync(
    DateTime start,
    DateTime end,
    int? apiEndpointId = null)
        {
            // Kald den nye repo-metode med apiEndpointId
            var systemEvents = await _repository.GetEventsByCreatedDateAsync(start, end, apiEndpointId);

            // Map entiteterne til "SystemEventQuery"
            return systemEvents.Select(e => new SystemEventQuery
            {
                SystemEventId = e.SystemEventId,
                Id = e.Id,
                Type = e.Type,
                CreatedDate = e.CreatedDate,
                CreatedDateLocal = e.CreatedDateLocal,
                Title = e.Title,
                Description = e.Description,
                Source = e.Source,
                ReferenceId = e.ReferenceId,
                ApiEndpointId = e.ApiEndpointId,
                SystemConnectorName = e.ApiEndpoint?.Name ?? "Unknown"
            }).ToList();
        }


    }
}
