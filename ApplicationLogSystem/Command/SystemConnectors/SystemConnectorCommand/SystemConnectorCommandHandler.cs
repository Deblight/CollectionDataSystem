using ApplicationLogSystem.Command.SystemConnectors.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.SystemConnectors.SystemConnectorCommand
{
    public class SystemConnectorCommandHandler : ISystemConnectorHandler
    {
        private readonly ISystemConnectorRepository _repository;
        private readonly ISystemConnectorService _connectorService;
        private readonly ISystemEventRepository _systemEventRepository;

        public SystemConnectorCommandHandler(ISystemConnectorRepository repository, ISystemConnectorService connectorService, ISystemEventRepository systemEventRepository)
        {
            _repository = repository;
            _connectorService = connectorService;
            _systemEventRepository = systemEventRepository;
        }

        // Create SystemConnector
        public async Task<int> CreateAsync(SystemConnectorDetailsCommand command)
        {
            // Validate command
            if (string.IsNullOrWhiteSpace(command.Name) || string.IsNullOrWhiteSpace(command.ApiEndpoint))
            {
                throw new ArgumentException("Name and ApiEndpoint must be provided.");
            }

            // Optionally authenticate using the service before creating the connector
            TokenResponse tokenResponse;
            try
            {
                tokenResponse = await _connectorService.AuthenticateAsync(command.ApiEndpoint, command.Authentication);
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException("Failed to authenticate the provided endpoint.", ex);
            }

            // Create SystemConnector object
            var systemConnector = new SystemConnector
            {
                Name = command.Name,
                ApiEndpoint = command.ApiEndpoint,
                CollectionApiEndpoint = command.CollectionApiEndpoint,
                Authentication = command.Authentication,
                AuthenticationType = command.AuthenticationType
            };

            await _repository.AddAsync(systemConnector);

            // Fetch and store logs in SystemEvent table after successful creation
            await FetchAndStoreSystemEventsAsync(systemConnector, tokenResponse.AccessToken);

            return systemConnector.SystemId;
        }

        // Update SystemConnector
        public async Task<bool> UpdateAsync(SystemConnectorDetailsCommand command)
        {
            if (!command.SystemId.HasValue)
            {
                throw new ArgumentException("SystemId must be provided for update operation.");
            }

            var systemConnector = await _repository.GetByIdAsync(command.SystemId.Value);
            if (systemConnector == null)
            {
                return false;
            }

            // Optionally authenticate using the service before updating the connector
            TokenResponse tokenResponse;
            try
            {
                tokenResponse = await _connectorService.AuthenticateAsync(command.ApiEndpoint, command.Authentication);
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException("Failed to authenticate the provided endpoint.", ex);
            }

            // Update properties
            systemConnector.Name = command.Name;
            systemConnector.ApiEndpoint = command.ApiEndpoint;
            systemConnector.CollectionApiEndpoint = command.CollectionApiEndpoint;
            systemConnector.Authentication = command.Authentication;
            systemConnector.AuthenticationType = command.AuthenticationType;

            await _repository.UpdateAsync(systemConnector);

            // Fetch and store logs in SystemEvent table after successful update
            await FetchAndStoreSystemEventsAsync(systemConnector, tokenResponse.AccessToken);

            return true;
        }

        // Fetch logs from external system and store them in SystemEvent table
        private async Task FetchAndStoreSystemEventsAsync(SystemConnector systemConnector, string token)
        {
            try
            {
                var logsJson = await _connectorService.GetDataAsync(systemConnector.CollectionApiEndpoint, token);
                var systemEvents = JsonSerializer.Deserialize<List<SystemEvent>>(logsJson, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                if (systemEvents != null)
                {
                    // Set the ApiEndpointId for each event to associate it with the SystemConnector
                    foreach (var systemEvent in systemEvents)
                    {
                        systemEvent.ApiEndpointId = systemConnector.SystemId;
                    }

                    // Save SystemEvents using the repository
                    await _systemEventRepository.AddRangeAsync(systemEvents);
                }
            }
            catch (Exception ex)
            {
                // Log error if available
                Console.WriteLine($"Error during fetching and storing logs: {ex.Message}");
            }
        }

        // Delete SystemConnector
        public async Task<bool> DeleteAsync(int systemId)
        {
            var systemConnector = await _repository.GetByIdAsync(systemId);
            if (systemConnector == null)
            {
                return false;
            }

            await _repository.DeleteAsync(systemConnector);
            return true;
        }
    }
}
