using System.Net.Http.Json;
using Microsoft.AspNetCore.WebUtilities;
using WebBlazorLogSystem.Models;
using System.Net.Http;
using WebBlazorLogSystem.Service.ServiceInterface;

namespace WebBlazorLogSystem.Service.Diagrams.LogsofSystem
{
    public class LogService : ILogService
    {
        private readonly HttpClient _httpClient;

        public LogService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<LogModel>> GetLogStatistics(DateTime startDate, DateTime endDate)
        {
            try
            {
                var queryParams = new Dictionary<string, string>
                {
                    { "StartDate", startDate.ToString("yyyy-MM-ddTHH:mm:ss") },
                    { "EndDate", endDate.ToString("yyyy-MM-ddTHH:mm:ss") }
                };

                var uri = QueryHelpers.AddQueryString("https://localhost:7173/api/LogFromDatabase", queryParams);
                var logs = await _httpClient.GetFromJsonAsync<List<LogModel>>(uri);
                return logs ?? new List<LogModel>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching log data: {ex.Message}");
                return new List<LogModel>();
            }
        }
    }
}
