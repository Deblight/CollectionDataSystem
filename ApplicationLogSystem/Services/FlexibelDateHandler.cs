using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services
{
    public class FlexibelDateHandler : IFlexibelDateHandler
    {
        private readonly ISystemEventRepository _repository;
        private readonly ILogger<FlexibelDateHandler> _logger;
        private readonly IAPIIDGetService _apiIdGetService;

        public FlexibelDateHandler(
            ISystemEventRepository repository,
            ILogger<FlexibelDateHandler> logger,
            IAPIIDGetService apiIdGetService)
        {
            _repository = repository;
            _logger = logger;
            _apiIdGetService = apiIdGetService;
        }

        public async Task<List<FlexibelCreatedDate>> GetEventsAsync(
     DateTime startDate,
     DateTime endDate,
     bool useCreatedDateLocal,
     int? apiEndpointId = null)
        {
            // Hent events fra databasen
            var events = await _repository.GetEventsAsync(startDate, endDate, useCreatedDateLocal, apiEndpointId);

            // Bestem interval
            var interval = DetermineInterval(startDate, endDate);

            // Generer intervaller
            var intervals = GenerateIntervals(startDate, endDate, interval);

            // Grupper data baseret på intervaller og typer
            var groupedData = new List<FlexibelCreatedDate>();

            foreach (var intervalStart in intervals)
            {
                var intervalEnd = intervalStart.Add(interval);

                foreach (var type in new[] { 1, 2, 3 }) // Eksempel: 1 = Event, 2 = Warning, 3 = Error
                {
                    var count = events.Count(e =>
                        (int)e.Type == type &&
                        (useCreatedDateLocal
                            ? e.CreatedDateLocal >= intervalStart && e.CreatedDateLocal < intervalEnd
                            : e.CreatedDate >= intervalStart && e.CreatedDate < intervalEnd));

                    // Tilføj data, selv hvis count er 0 for at sikre komplette intervaller
                    groupedData.Add(new FlexibelCreatedDate
                    {
                        SystemEventId = 0, // Ikke nødvendigt for grupperede data
                        Type = type,
                        Count = count,
                        ApiEndpointId = apiEndpointId ?? 0,
                        SystemConnectorName = events.FirstOrDefault()?.SystemConnectorName ?? "Unknown",
                        CreatedDate = intervalStart,
                        CreatedDateLocal = intervalStart
                    });
                }
            }

            return groupedData.OrderBy(d => d.CreatedDate).ToList();
        }




        public async Task<List<ApiEndpoint>> GetApiEndpointsAsync()
        {
            return await _repository.GetApiEndpointsAsync();
        }
        private TimeSpan DetermineInterval(DateTime startDate, DateTime endDate)
        {
            var totalDays = (endDate - startDate).TotalDays;

            return totalDays switch
            {
                <= 1 => TimeSpan.FromHours(1), // Hver time
                <= 2 => TimeSpan.FromHours(6), // Hver 6. time
                <= 7 => TimeSpan.FromHours(12), // Hver 12. time
                <= 30 => TimeSpan.FromDays(1), // Hver dag
                <= 90 => TimeSpan.FromDays(7), // Hver uge
                _ => TimeSpan.FromDays(30) // Hver måned
            };
        }



        private List<DateTime> GenerateIntervals(DateTime startDate, DateTime endDate, TimeSpan interval)
        {
            var intervals = new List<DateTime>();
            var current = startDate;

            while (current < endDate)
            {
                intervals.Add(current);
                current = current.Add(interval);
            }

            return intervals;
        }




    }
}
