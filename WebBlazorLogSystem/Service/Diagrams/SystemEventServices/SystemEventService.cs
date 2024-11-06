using System.Net.Http.Json;
using ApplicationLogSystem.Services.ServiceModel;
using Microsoft.AspNetCore.WebUtilities;
using WebBlazorLogSystem.Models;
using WebBlazorLogSystem.Service.ServiceInterface;

namespace WebBlazorLogSystem.Service.Diagrams.SystemEventServices
{
    public class SystemEventService : ISystemEventService
    {
        private readonly HttpClient _httpClient;

        public SystemEventService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<SystemEventWeb>> GetSystemEvents(DateTime startDate, DateTime endDate)
        {
            try
            {
                if (startDate == endDate)
                {
                    endDate = endDate.AddDays(1).AddTicks(-1); // End of the day
                }

                var queryParams = new Dictionary<string, string>
                {
                    { "StartDate", startDate.ToString("yyyy-MM-ddTHH:mm:ss") },
                    { "EndDate", endDate.ToString("yyyy-MM-ddTHH:mm:ss") }
                };

                var uri = QueryHelpers.AddQueryString("https://localhost:7173/api/SystemEvent/GetAll", queryParams);
                var systemEvents = await _httpClient.GetFromJsonAsync<List<SystemEventWeb>>(uri);
                return systemEvents ?? new List<SystemEventWeb>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching system event data: {ex.Message}");
                return new List<SystemEventWeb>();
            }
        }

        // NEW METHOD: Get historical events with interval and filters
        public async Task<List<SystemSignalRDTOUI>> GetHistoricalEventsAsync(DateTime endTime, int intervalMinutes, int? apiEndpointId = null)
        {
            try
            {
                // Define query parameters
                var queryParams = new Dictionary<string, string>
        {
            { "endTime", endTime.ToString("o") },  // "o" for ISO 8601 format (UTC standard)
            { "intervalMinutes", intervalMinutes.ToString() }
        };

                if (apiEndpointId.HasValue)
                {
                    queryParams.Add("apiEndpointId", apiEndpointId.Value.ToString());
                }

                var uri = QueryHelpers.AddQueryString("https://localhost:7173/api/SystemEvent/GetHistoricalEvents", queryParams);

                // Fetch data from API
                var historicalEvents = await _httpClient.GetFromJsonAsync<List<SystemSignalRDTOUI>>(uri);

                return historicalEvents ?? new List<SystemSignalRDTOUI>();
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"HTTP error fetching historical events: {httpEx.Message}");
                return new List<SystemSignalRDTOUI>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching historical event data: {ex.Message}");
                return new List<SystemSignalRDTOUI>();
            }
        }
        public async Task<List<SystemEventWeb>> GetGraphDataByTimeRangeAsync(DateTime startTime, DateTime endTime, int? apiEndpointId = null, bool useLocalDate = false)
        {
            try
            {
                // Define query parameters
                var queryParams = new Dictionary<string, string>
                {
                    { "startTime", startTime.ToString("yyyy-MM-ddTHH:mm:ss") },
                    { "endTime", endTime.ToString("yyyy-MM-ddTHH:mm:ss") },
                    { "useLocalDate", useLocalDate.ToString().ToLower() } // Convert to "true" or "false"
                };

                if (apiEndpointId.HasValue)
                {
                    queryParams.Add("apiEndpointId", apiEndpointId.Value.ToString());
                }

                var uri = QueryHelpers.AddQueryString("https://localhost:7173/api/SystemEvent/GetGraphDataByTimeRange", queryParams);

                // Fetch data from API
                var graphDataEvents = await _httpClient.GetFromJsonAsync<List<SystemEventWeb>>(uri);

                return graphDataEvents ?? new List<SystemEventWeb>();
            }
            catch (HttpRequestException httpEx)
            {
                Console.WriteLine($"HTTP error fetching graph data events: {httpEx.Message}");
                return new List<SystemEventWeb>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching graph data events: {ex.Message}");
                return new List<SystemEventWeb>();
            }
        }
    }
}
