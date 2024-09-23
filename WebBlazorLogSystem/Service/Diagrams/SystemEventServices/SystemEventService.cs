using System.Net.Http.Json;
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
                // Ensure the query parameters include the full day for the same start and end date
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


    }
}
