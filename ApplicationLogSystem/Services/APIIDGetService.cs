using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services
{
    public class APIIDGetService : IAPIIDGetService
    {
        private readonly ISystemEventRepository _repository;
        private readonly ILogger<APIIDGetService> _logger;
        private readonly List<ApiEndpoint> _cachedApiEndpoints; // Cacher API-endpoints

        public APIIDGetService(ISystemEventRepository repository, ILogger<APIIDGetService> logger)
        {
            _repository = repository;
            _logger = logger;
            _cachedApiEndpoints = new List<ApiEndpoint>();

            // Initialiser API-endpoints synkront
            Task.Run(async () => await InitializeApiEndpointsAsync()).Wait();
        }

        public async Task InitializeApiEndpointsAsync()
        {
            try
            {
                _logger.LogInformation("Fetching and caching API Endpoints...");
                var apiEndpoints = await _repository.GetApiEndpointsAsync();

                _cachedApiEndpoints.Clear();
                _cachedApiEndpoints.AddRange(apiEndpoints
                    .GroupBy(e => e.ApiEndpointId)
                    .Select(g => new ApiEndpoint
                    {
                        ApiEndpointId = g.Key,
                        SystemConnectorName = g.First().SystemConnectorName
                    }));

                _logger.LogInformation("Cached {Count} API Endpoints", _cachedApiEndpoints.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize API endpoints.");
                throw;
            }
        }

        public List<ApiEndpoint> GetCachedApiEndpoints()
        {
            return _cachedApiEndpoints;
        }
    }
}
