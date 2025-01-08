using ApplicationLogSystem.Services.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApplicationLogSystem.Services.Interface;
using Microsoft.Extensions.Logging;
using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
namespace ApplicationLogSystem.Services
{
    public class SystemEventServiceApplication : ISystemEventServiceApplication
    {
        private readonly ISystemEventRepository _repository;
        private readonly INotificationService _notificationService;

        private readonly ILogger<SystemEventServiceApplication> _logger;

        public SystemEventServiceApplication(
            ISystemEventRepository repository,
            INotificationService notificationService,

            ILogger<SystemEventServiceApplication> logger)
        {
            _repository = repository;
            _notificationService = notificationService;

            _logger = logger;
        }

        public async Task<List<SystemSignalRDTO>> GetHistoricalEventsAsync(
            DateTime startDate,
            DateTime endDate,
            int intervalMinutes,
            int? apiEndpointId = null)
        {
            try
            {
                // Start polling når historisk data hentes.


                _logger.LogInformation("Fetching events from {StartDate} to {EndDate} with interval: {IntervalMinutes} minutes",
                    startDate, endDate, intervalMinutes);

                var events = await _repository.GetEventsByIntervalAsync(startDate, endDate, intervalMinutes, apiEndpointId);
                var allIntervals = GenerateIntervals(startDate, endDate, intervalMinutes);

                string connectorName = events.FirstOrDefault()?.SystemConnectorName ?? "N/A";

                var filledData = allIntervals.SelectMany(interval =>
                    new[]
                    {
                    new SystemSignalRDTO
                    {
                        IntervalStart = interval,
                        Type = 1,
                        Count = events.Where(e => e.IntervalStart == interval && e.Type == 1).Sum(e => e.Count),
                        ApiEndpointId = apiEndpointId ?? 0,
                        SystemConnectorName = connectorName
                    },
                    new SystemSignalRDTO
                    {
                        IntervalStart = interval,
                        Type = 2,
                        Count = events.Where(e => e.IntervalStart == interval && e.Type == 2).Sum(e => e.Count),
                        ApiEndpointId = apiEndpointId ?? 0,
                        SystemConnectorName = connectorName
                    },
                    new SystemSignalRDTO
                    {
                        IntervalStart = interval,
                        Type = 3,
                        Count = events.Where(e => e.IntervalStart == interval && e.Type == 3).Sum(e => e.Count),
                        ApiEndpointId = apiEndpointId ?? 0,
                        SystemConnectorName = connectorName
                    }
                    }).ToList();

                _logger.LogInformation("Fetched {Count} historical events", filledData.Count);
                return filledData.OrderBy(d => d.IntervalStart).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching historical events");
                throw;
            }
        }




        public async Task SendLiveEventUpdatesAsync(
               DateTime startDate,
               int intervalMinutes,
               int? apiEndpointId = null)
        {
            try
            {
                // Beregn slutdato baseret på interval
                var endDate = startDate.AddMinutes(intervalMinutes);

                // Hent kun data mellem startDate og endDate
                var liveEvents = await GetHistoricalEventsAsync(startDate, endDate, intervalMinutes, apiEndpointId);

                // Send opdateringer til SignalR
                foreach (var systemEvent in liveEvents)
                {
                    _logger.LogDebug("Sending live event: IntervalStart={IntervalStart}, Type={Type}, Count={Count}",
                        systemEvent.IntervalStart, systemEvent.Type, systemEvent.Count);

                    await _notificationService.NotifySystemEventDTOAsync(systemEvent);
                }

                _logger.LogInformation("Live updates sent successfully for interval {Start} to {End}.", startDate, endDate);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending live event updates.");
                throw;
            }
        }



        private List<DateTime> GenerateIntervals(DateTime startTime, DateTime endTime, int intervalMinutes)
        {
            var intervals = new List<DateTime>();

            // Start fra startTime og gå frem med intervalMinutes, indtil vi når endTime
            for (var time = new DateTime(
                    startTime.Year,
                    startTime.Month,
                    startTime.Day,
                    startTime.Hour,
                    startTime.Minute / intervalMinutes * intervalMinutes,
                    0);
                 time <= endTime;
                 time = time.AddMinutes(intervalMinutes))
            {
                intervals.Add(time);
            }

            return intervals;
        }


        private int GetLookBackMinutes(int intervalMinutes)
        {
            return intervalMinutes switch
            {
                1 => 10,      // 10 minutter
                5 => 30,      // 30 minutter
                10 => 60,     // 1 time
                15 => 180,    // 3 timer
                30 => 360,    // 6 timer
                60 => 1440,   // 24 timer
                _ => 10       // Standard til 10 minutter
            };
        }
    }
}