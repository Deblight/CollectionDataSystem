using ApplicationLogSystem.Command.SystemEvents.SystemEventCommands;
using ApplicationLogSystem.Command.SystemEvents;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Command.SystemEvents.Interface;

namespace ApplicationLogSystem.Services
{
    public class SystemConnectorService : ISystemConnectorService
    {
        private readonly HttpClient _httpClient;
        private readonly ISystemEventRepository _systemEventRepository;
        private readonly ISystemConnectorRepository _systemConnectorRepository;
        private readonly ILogger<SystemConnectorService> _logger;

        private readonly ISystemEventHandler _systemEventCommandHandler;

        public SystemConnectorService(HttpClient httpClient, ISystemEventRepository systemEventRepository, ISystemConnectorRepository systemConnectorRepository, ILogger<SystemConnectorService> logger, ISystemEventHandler systemEventCommandHandler)
        {
            _httpClient = httpClient;
            _systemEventRepository = systemEventRepository;
            _systemConnectorRepository = systemConnectorRepository;
            _logger = logger;
            _systemEventCommandHandler = systemEventCommandHandler;
        }


        // Authenticate and get a token from the external system
        public async Task<TokenResponse> AuthenticateAsync(string apiEndpoint, string authentication)
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, apiEndpoint)
            {
                Content = new StringContent(JsonSerializer.Serialize(new
                {
                    apiKey = authentication // Correct field name according to your API
                }), System.Text.Encoding.UTF8, "application/json-patch+json") // Correct the content type
            };

            // Send the request and get the response
            var response = await _httpClient.SendAsync(requestMessage);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to authenticate with external API. Status Code: {StatusCode}", response.StatusCode);
                throw new HttpRequestException($"Failed to authenticate with external API. Status Code: {response.StatusCode}");
            }

            // Read the response data
            var responseData = await response.Content.ReadAsStringAsync();
            _logger.LogDebug($"Authentication Response Data: {responseData}");

            // Deserialize the response
            var tokenWrapper = JsonSerializer.Deserialize<TokenResponseWrapper>(responseData, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true // Allows for case-insensitive property matching
            });

            // Validate the response
            if (tokenWrapper?.JsonWebToken == null || string.IsNullOrEmpty(tokenWrapper.JsonWebToken.AccessToken))
            {
                _logger.LogError("Authentication response does not contain a valid access token.");
                throw new InvalidOperationException("Authentication response does not contain a valid access token.");
            }

            return tokenWrapper.JsonWebToken;
        }

        // Renew the token
        public async Task<TokenResponse> RenewTokenAsync(string apiEndpoint, string currentToken)
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, $"{apiEndpoint}/renew")
            {
                Headers = { Authorization = new AuthenticationHeaderValue("Bearer", currentToken) }
            };

            var response = await _httpClient.SendAsync(requestMessage);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to renew token with external API. Status Code: {StatusCode}", response.StatusCode);
                throw new HttpRequestException("Failed to renew token with external API.");
            }

            var responseData = await response.Content.ReadAsStringAsync();
            _logger.LogDebug($"Token Renewal Response Data: {responseData}");

            var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseData, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.AccessToken))
            {
                _logger.LogError("Token renewal response does not contain a valid access token.");
                throw new InvalidOperationException("Token renewal response does not contain a valid access token.");
            }

            return tokenResponse;
        }

        // Get data from the external system using the token
        public async Task<string> GetDataAsync(string apiEndpoint, string token)
        {
            _logger.LogDebug("Requesting data from: {ApiEndpoint} with token: {Token}", apiEndpoint, token);

            var requestMessage = new HttpRequestMessage(HttpMethod.Get, apiEndpoint);
            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(requestMessage);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to fetch data from external API. Status Code: {StatusCode}, Response: {Response}", response.StatusCode, await response.Content.ReadAsStringAsync());
                throw new HttpRequestException("Failed to fetch data from external API.");
            }

            return await response.Content.ReadAsStringAsync();
        }


        // Fetch logs and store them in the database
        // Fetch logs and store them in the database
        public async Task FetchAndStoreLogsAsync(List<int> systemConnectorIds)
        {
            try
            {
                // Create a list to hold the tasks for each connector
                var tasks = new List<Task>();

                // Loop through each systemConnectorId and create a task to fetch logs
                foreach (var systemConnectorId in systemConnectorIds)
                {
                    tasks.Add(FetchAndStoreLogsForConnectorAsync(systemConnectorId));
                }

                // Wait for all tasks to complete concurrently
                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during fetching and storing logs for multiple connectors.");
                throw;
            }
        }

        public async Task FetchAndStoreLogsAsync(int systemConnectorId)
        {
            await FetchAndStoreLogsForConnectorAsync(systemConnectorId);
        }

        private async Task FetchAndStoreLogsForConnectorAsync(int systemConnectorId)
        {
            _logger.LogInformation("SystemConnectorService: FetchAndStoreLogsAsync called.");
            try
            {
                // Hent systemConnector fra repository
                var systemConnector = await _systemConnectorRepository.GetByIdAsync(systemConnectorId);
                if (systemConnector == null)
                {
                    throw new ArgumentException("Invalid SystemConnector ID");
                }

                // Autentificér og få token
                var tokenResponse = await AuthenticateAsync(systemConnector.ApiEndpoint, systemConnector.Authentication);
                string token = tokenResponse.AccessToken;

                // Find sidste hændelse og starttidspunkt
                var latestEvent = await _systemEventRepository.GetLatestEventByApiEndpointIdAsync(systemConnectorId);
                DateTime startDate = latestEvent?.CreatedDate ?? new DateTime(2024, 10, 25);
                int? lastFetchedId = latestEvent?.Id;

                bool hasMoreData = true;

                while (hasMoreData)
                {
                    // Formater collectionApiEndpoint med startdato og eventuelt lastId
                    string collectionApiEndpoint = $"{systemConnector.CollectionApiEndpoint}?from={startDate:yyyy-MM-ddTHH\\:mm\\:ss}";

                    if (lastFetchedId.HasValue)
                    {
                        collectionApiEndpoint += $"&lastId={lastFetchedId.Value}";
                    }

                    // Log den fulde URL for debugging
                    _logger.LogInformation("Fetching data from URL: {CollectionApiEndpoint}", collectionApiEndpoint);

                    // Hent data fra API
                    var logsJson = await GetDataAsync(collectionApiEndpoint, token);
                    var systemEvents = JsonSerializer.Deserialize<List<SystemEvent>>(logsJson, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        PropertyNameCaseInsensitive = true
                    });

                    if (systemEvents == null || systemEvents.Count == 0)
                    {
                        hasMoreData = false;
                        continue;
                    }

                    foreach (var systemEvent in systemEvents)
                    {
                        systemEvent.ApiEndpointId = systemConnectorId;
                    }

                    await SaveEventsInBatchesAsync(systemEvents);

                    // Opdater startdato og lastFetchedId for næste anmodning
                    startDate = systemEvents.Max(evt => evt.CreatedDate);
                    lastFetchedId = systemEvents.Max(evt => evt.Id);

                    await Task.Delay(1000); // Pause mellem anmodninger for at undgå overbelastning
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during fetching and storing logs for SystemConnector ID: {SystemConnectorId}", systemConnectorId);
                throw;
            }
        }




        private async Task SaveEventsInBatchesAsync(List<SystemEvent> systemEvents, int batchSize = 300)
        {
            _logger.LogDebug("SaveEventsInBatchesAsync triggered.");  // Add the log here
            _logger.LogInformation("SystemConnectorService: FetchAndStoreLogsAsync called.");


            for (int i = 0; i < systemEvents.Count; i += batchSize)
            {
                var batch = systemEvents.Skip(i).Take(batchSize).ToList();
                _logger.LogDebug("Saving batch starting from index {Index} with count {Count}", i, batch.Count);

                foreach (var evt in batch)
                {
                    // Ensure that the Title is not null or empty
                    if (string.IsNullOrEmpty(evt.Title))
                    {
                        evt.Title = "Unknown Title"; // Set a default title if it's missing
                    }

                    // Ensure Source has a value as well
                    if (string.IsNullOrEmpty(evt.Source))
                    {
                        evt.Source = "Unknown Source";
                    }

                    _logger.LogDebug("Event to be saved: Title: {Title}, CreatedDate: {CreatedDate}, ApiEndpointId: {ApiEndpointId}", evt.Title, evt.CreatedDate, evt.ApiEndpointId);

                    // Set CreatedDateLocal to the current local DateTime
                    evt.CreatedDateLocal = DateTime.Now;

                    // Check if the event already exists in the database using Id
                    bool exists = await _systemEventRepository.ExistsByIdAsync(evt.Id);
                    if (exists)
                    {
                        _logger.LogDebug("Skipping event as it already exists: Id: {Id}, CreatedDate: {CreatedDateLocal}", evt.Id, evt.CreatedDateLocal);
                        continue;
                    }

                    try
                    {
                        var command = new SystemEventCommand
                        {
                            Id = evt.Id,
                            Title = evt.Title,
                            CreatedDate = evt.CreatedDate,
                            CreatedDateLocal = evt.CreatedDateLocal, // Add the local time
                            Description = evt.Description,
                            Source = evt.Source,
                            ReferenceId = evt.ReferenceId,
                            ApiEndpointId = evt.ApiEndpointId,
                            Type = evt.Type
                        };

                        // Call CreateAsync() to save the event and trigger SignalR notification
                        await _systemEventCommandHandler.CreateAsync(command);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error while saving event with Id: {Id}, Title: {Title}, CreatedDate: {CreatedDate}, ApiEndpointId: {ApiEndpointId}", evt.Id, evt.Title, evt.CreatedDate, evt.ApiEndpointId);
                        throw; // Stop the process and investigate the error
                    }
                }
            }
        }






    }
}