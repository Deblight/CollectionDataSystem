using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Queries.SystemConnector.Interface;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.SystemConnector.SystemConnectorQueries
{
    public class SystemConnectorQueryHandler : ISystemConnectorQuery
    {
        private readonly ISystemConnectorRepository _repository;
        private readonly ISystemConnectorService _connectorService;

        public SystemConnectorQueryHandler(ISystemConnectorRepository repository, ISystemConnectorService connectorService)
        {
            _repository = repository;
            _connectorService = connectorService;
        }

        // Get a specific SystemConnector by ID
        public async Task<SystemConnectorQuery> GetByIdAsync(int systemId)
        {
            var systemConnector = await _repository.GetByIdAsync(systemId);
            if (systemConnector == null)
            {
                return null;
            }

            try
            {
                // Authenticate and get the token response
                var tokenResponse = await _connectorService.AuthenticateAsync(systemConnector.ApiEndpoint, systemConnector.Authentication);

                // Use the AccessToken from the token response to get data
                var data = await _connectorService.GetDataAsync(systemConnector.CollectionApiEndpoint, tokenResponse.AccessToken);

                // Optionally, you can use 'data' as needed, maybe add it to SystemConnectorQuery if required
            }
            catch (HttpRequestException ex)
            {
                // Handle the error appropriately, such as logging it
                Console.WriteLine($"Error during data retrieval: {ex.Message}");
            }

            return new SystemConnectorQuery
            {
                SystemId = systemConnector.SystemId,
                Name = systemConnector.Name,
                CollectionApiEndpoint = systemConnector.CollectionApiEndpoint,
                ApiEndpoint = systemConnector.ApiEndpoint,
                Authentication = systemConnector.Authentication,
                AuthenticationType = systemConnector.AuthenticationType
                // You could add more fields from the fetched data if necessary
            };
        }

        // Get all SystemConnectors
        public async Task<List<SystemConnectorQuery>> GetAllAsync()
        {
            var systemConnectors = await _repository.GetAllAsync();
            return systemConnectors.Select(systemConnector => new SystemConnectorQuery
            {
                SystemId = systemConnector.SystemId,
                Name = systemConnector.Name,
                CollectionApiEndpoint = systemConnector.CollectionApiEndpoint,
                ApiEndpoint = systemConnector.ApiEndpoint,
                Authentication = systemConnector.Authentication,
                AuthenticationType = systemConnector.AuthenticationType
            }).ToList();
        }
    }
}
