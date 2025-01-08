using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WebBlazorLogSystem.Models;
using WebBlazorLogSystem.Service.ServiceInterface;
using System.Collections.Generic;

namespace WebBlazorLogSystem.Service.ChartServices
{
    public class ChartConfigurationService : IChartConfigurationService
    {
        private readonly HttpClient _httpClient;

        public ChartConfigurationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Fetch all chart configurations for a user
        public async Task<List<ChartConfigurationWeb>> GetAllChartConfigurations(int userId)
        {
            var response = await _httpClient.GetFromJsonAsync<List<ChartConfigurationWeb>>($"https://localhost:7173/api/chartconfiguration/user/{userId}");
            return response ?? new List<ChartConfigurationWeb>();
        }

        // Create a new chart configuration
        public async Task<int> CreateChartConfiguration(ChartConfigurationWeb chartModel)
        {
            var response = await _httpClient.PostAsJsonAsync("https://localhost:7173/api/chartconfiguration", chartModel);
            if (response.IsSuccessStatusCode)
            {
                var chartId = await response.Content.ReadFromJsonAsync<int>();
                return chartId;
            }
            return 0;
        }

        // Update an existing chart configuration
        public async Task<bool> UpdateChartConfiguration(int chartConfigurationId, ChartConfigurationWeb chartModel)
        {
            var response = await _httpClient.PutAsJsonAsync($"https://localhost:7173/api/chartconfiguration/{chartConfigurationId}", chartModel);
            return response.IsSuccessStatusCode;
        }

        // Delete a chart configuration by ID
        public async Task<bool> DeleteChartConfiguration(int chartConfigurationId)
        {
            var response = await _httpClient.DeleteAsync($"https://localhost:7173/api/chartconfiguration/{chartConfigurationId}");
            return response.IsSuccessStatusCode;
        }
    }
}
