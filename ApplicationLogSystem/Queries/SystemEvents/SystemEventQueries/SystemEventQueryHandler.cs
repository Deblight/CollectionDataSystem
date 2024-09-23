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
                Id = systemEvent.Id, // Include DanId
                Type = systemEvent.Type,
                CreatedDate = systemEvent.CreatedDate, // UTC Date
                CreatedDateLocal = systemEvent.CreatedDateLocal, // Local Date
                Title = systemEvent.Title,
                Description = systemEvent.Description,
                Source = systemEvent.Source,
                ReferenceId = systemEvent.ReferenceId,
                ApiEndpointId = systemEvent.ApiEndpointId
            }).ToList();
        }
    }
}
