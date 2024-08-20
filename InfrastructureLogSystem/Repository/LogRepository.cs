using DomainLogSystem.Models;
using ApplicationLogSystem.IRepository;
using InfrastructureLogSystem.DataContext;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace InfrastructureLogSystem.Repository
{
    public class LogRepository : ILogRepository
    {
        private readonly DBContextModels _context;
        private readonly HttpClient _httpClient;

        public LogRepository(DBContextModels context, HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;
        }

        public async Task<int> AddAsync(Log log)
        {
            _context.Logs.Add(log);
            return await _context.SaveChangesAsync(); // returnerer antal ændrede rækker (1 ved succesfuld tilføjelse)
        }

        public async Task<IEnumerable<Log>> GetAllAsync()
        {
            return await _context.Logs.ToListAsync(); // returnerer alle logposter som en liste
        }

        public async Task<Log> GetByIdAsync(int logId)
        {
            return await _context.Logs.FindAsync(logId); // returnerer en specifik logpost baseret på ID
        }

        // Her placerer du FetchLogsFromApiAsync metoden
        public async Task<IEnumerable<Log>> FetchLogsFromApiAsync(string apiUrl)
        {
            var response = await _httpClient.GetAsync(apiUrl);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Fejl ved hentning af data fra API: {response.StatusCode}");
            }

            var jsonData = await response.Content.ReadAsStringAsync();
            var logs = JsonSerializer.Deserialize<IEnumerable<Log>>(jsonData);

            // Gem de hentede logs i databasen
            foreach (var log in logs)
            {
                if (log != null)
                {
                    await AddAsync(log);
                }
            }

            return logs;
        }
    }
}
