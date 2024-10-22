using System.Net.Http.Json;  // For at kunne bruge ReadFromJsonAsync
using WebBlazorLogSystem.Models;
using WebBlazorLogSystem.Service.ServiceInterface;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using ApplicationLogSystem.Services.ServiceModel;

namespace WebBlazorLogSystem.Service.Diagrams.SystemEventServices
{
    public class PullingService : IPullingService
    {
        private readonly HttpClient _httpClient;

        public PullingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task StartPollingAsync()
        {
            var response = await _httpClient.PostAsync("https://localhost:7173/api/Polling/startpolling", null);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Polling started successfully.");
            }
            else
            {
                Console.WriteLine("Failed to start polling.");
            }
        }

        public async Task<List<SystemSignalRDTO>> GetEventsByPeriodAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                // Formaterer datoerne uden millisekunder
                var start = startDate.ToString("yyyy-MM-ddTHH:mm:ss");
                var end = endDate.ToString("yyyy-MM-ddTHH:mm:ss");

                var response = await _httpClient.GetAsync($"https://localhost:7173/api/Polling/getEventsByPeriod?startDate={start}&endDate={end}");

                if (response.IsSuccessStatusCode)
                {
                    var events = await response.Content.ReadFromJsonAsync<List<SystemSignalRDTO>>();
                    Console.WriteLine("Successfully fetched events for the given period.");
                    return events ?? new List<SystemSignalRDTO>();
                }
                else
                {
                    Console.WriteLine($"Failed to fetch events for the given period. Status Code: {response.StatusCode}");
                    return new List<SystemSignalRDTO>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching events for the given period: {ex.Message}");
                return new List<SystemSignalRDTO>();
            }
        }

    }
}
