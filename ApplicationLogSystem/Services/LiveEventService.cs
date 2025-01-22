using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services
{
    public class LiveEventService : ILiveEventService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly INotificationService _notificationService;
        private readonly ILogger<LiveEventService> _logger;

        private readonly ConcurrentDictionary<(int, int?), CancellationTokenSource> _loops
            = new ConcurrentDictionary<(int, int?), CancellationTokenSource>();

        public LiveEventService(
            IServiceScopeFactory scopeFactory,
            INotificationService notificationService,
            ILogger<LiveEventService> logger)
        {
            _scopeFactory = scopeFactory;
            _notificationService = notificationService;
            _logger = logger;
        }

        public async Task CreateEventAsync(SystemEvent systemEvent)
        {
            using var scope = _scopeFactory.CreateScope();
            var eventRepository = scope.ServiceProvider.GetRequiredService<ISystemEventRepository>();
            await eventRepository.AddAsync(systemEvent);
            _logger.LogInformation("Event created with ID={0}", systemEvent.Id);
        }

        public async Task StartLiveUpdatesAsync(int intervalMinutes, int? apiEndpointId)
        {
            var key = (intervalMinutes, apiEndpointId);

            if (_loops.ContainsKey(key))
            {
                _logger.LogWarning("Loop already running for interval={0}, endpoint={1}. Skipping...",
                    intervalMinutes, apiEndpointId);
                return;
            }

            _logger.LogInformation("Starting live updates: interval={0}, endpoint={1}",
                intervalMinutes, apiEndpointId);

            var cts = new CancellationTokenSource();
            _loops[key] = cts;

            _ = Task.Run(() => RunUpdateLoop(intervalMinutes, apiEndpointId, cts.Token), cts.Token);
        }

        private async Task RunUpdateLoop(int intervalMinutes, int? apiEndpointId, CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    var now = DateTime.Now;
                    var endTime = new DateTime(
                        now.Year,
                        now.Month,
                        now.Day,
                        now.Hour,
                        (now.Minute / intervalMinutes) * intervalMinutes,
                        0);
                    var startTime = endTime.AddMinutes(-intervalMinutes);

                    _logger.LogDebug("Fetching events for interval={0}, endpoint={1}, Start={2}, End={3}",
                        intervalMinutes, apiEndpointId, startTime, endTime);

                    using var scope = _scopeFactory.CreateScope();
                    var eventRepository = scope.ServiceProvider.GetRequiredService<ISystemEventRepository>();

                    var liveEvents = await eventRepository.GetLiveEventsAsync(
                        startTime, endTime, intervalMinutes, apiEndpointId);

                    // Pass 'intervalMinutes' so SendLiveEventUpdatesAsync can set LoopInterval
                    await SendLiveEventUpdatesAsync(liveEvents, intervalMinutes);

                    var nextTime = endTime.AddMinutes(intervalMinutes);
                    var delay = nextTime - DateTime.Now;
                    if (delay.TotalMilliseconds > 0)
                    {
                        _logger.LogDebug("Sleeping {0} ms for interval={1}, endpoint={2}",
                            delay.TotalMilliseconds, intervalMinutes, apiEndpointId);
                        await Task.Delay(delay, token);
                    }
                }
            }
            catch (TaskCanceledException)
            {
                _logger.LogInformation("Loop canceled for interval={0}, endpoint={1}",
                    intervalMinutes, apiEndpointId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in loop for interval={0}, endpoint={1}",
                    intervalMinutes, apiEndpointId);
            }
            finally
            {
                _logger.LogInformation("Loop stopping for interval={0}, endpoint={1}",
                    intervalMinutes, apiEndpointId);

                _loops.TryRemove((intervalMinutes, apiEndpointId), out _);
            }
        }

        private async Task SendLiveEventUpdatesAsync(List<LiveDataServiceModel> liveEvents, int loopInterval)
        {
            var distinct = liveEvents
                .GroupBy(e => new { e.IntervalStart, e.Type })
                .Select(g => g.First())
                .ToList();

            foreach (var ev in distinct)
            {
                try
                {
                    _logger.LogDebug("Sending update: Start={0}, Type={1}, Count={2}",
                        ev.IntervalStart, ev.Type, ev.Count);

                    // Now we can safely attach 'loopInterval'
                    await _notificationService.NotifySystemEventDTOAsync(new SystemSignalRDTO
                    {
                        IntervalStart = ev.IntervalStart,
                        Type = ev.Type,
                        Count = ev.Count,
                        ApiEndpointId = ev.ApiEndpointId,
                        SystemConnectorName = ev.SystemConnectorName,
                        LoopInterval = loopInterval
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending event update: Start={0}, Type={1}",
                        ev.IntervalStart, ev.Type);
                }
            }
        }

        public void StopLiveUpdates(int intervalMinutes, int? apiEndpointId)
        {
            var key = (intervalMinutes, apiEndpointId);
            if (_loops.TryGetValue(key, out var cts))
            {
                _logger.LogInformation("Stopping loop for interval={0}, endpoint={1}",
                    intervalMinutes, apiEndpointId);
                cts.Cancel();
            }
            else
            {
                _logger.LogWarning("No loop found for interval={0}, endpoint={1} to stop.",
                    intervalMinutes, apiEndpointId);
            }
        }

        public async Task StartLiveUpdatesAsync(int intervalMinutes)
            => await StartLiveUpdatesAsync(intervalMinutes, null);

        public void StopAllLiveUpdates()
        {
            foreach (var kv in _loops)
            {
                kv.Value.Cancel();
            }
            _loops.Clear();
            _logger.LogInformation("Stopped all loops.");
        }
    }
}
