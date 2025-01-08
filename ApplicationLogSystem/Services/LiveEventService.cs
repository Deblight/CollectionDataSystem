using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services
{
    public class LiveEventService : ILiveEventService
    {
        private readonly ISystemEventRepository _eventRepository;
        private readonly INotificationService _notificationService;
        private readonly ILogger<LiveEventService> _logger;
        private CancellationTokenSource _cancellationTokenSource;
        private static bool _isRunning = false;

        public LiveEventService(
            ISystemEventRepository eventRepository,
            INotificationService notificationService,
            ILogger<LiveEventService> logger)
        {
            _eventRepository = eventRepository;
            _notificationService = notificationService;
            _logger = logger;
        }

        // 1) Den gamle metode (krævet af ILiveEventService)
        public async Task StartLiveUpdatesAsync(int intervalMinutes)
        {
            if (_isRunning)
            {
                _logger.LogWarning("StartLiveUpdatesAsync already running. Skipping...");
                return;
            }

            _logger.LogInformation("Starting StartLiveUpdatesAsync with IntervalMinutes={IntervalMinutes}", intervalMinutes);
            _isRunning = true;

            try
            {
                if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
                {
                    _logger.LogWarning("Live updates are already running.");
                    return;
                }

                _cancellationTokenSource = new CancellationTokenSource();

                while (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    var currentTime = DateTime.Now;
                    var endTime = new DateTime(
                        currentTime.Year,
                        currentTime.Month,
                        currentTime.Day,
                        currentTime.Hour,
                        (currentTime.Minute / intervalMinutes) * intervalMinutes,
                        0);
                    var startTime = endTime.AddMinutes(-intervalMinutes);

                    _logger.LogDebug("Fetching live events for StartTime={StartTime}, EndTime={EndTime}", startTime, endTime);

                    // Hent data fra repository uden ApiEndpointId (null)
                    var liveEvents = await _eventRepository.GetLiveEventsAsync(startTime, endTime, intervalMinutes, null);

                    _logger.LogInformation("Live events fetched: {Count}", liveEvents.Count);

                    await SendLiveEventUpdatesAsync(liveEvents);

                    var delayTime = endTime.AddMinutes(intervalMinutes) - DateTime.Now;
                    if (delayTime.TotalMilliseconds > 0)
                    {
                        _logger.LogDebug("Waiting for next interval: {Delay} ms", delayTime.TotalMilliseconds);
                        await Task.Delay(delayTime, _cancellationTokenSource.Token);
                    }
                }
            }
            catch (TaskCanceledException)
            {
                _logger.LogInformation("Live updates stopped.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in live updates.");
            }
            finally
            {
                _isRunning = false;
                _logger.LogInformation("Live updates have stopped.");
            }
        }

        // 2) Ny overload, hvor man kan angive ApiEndpointId
        public async Task StartLiveUpdatesAsync(int intervalMinutes, int? apiEndpointId)
        {
            if (_isRunning)
            {
                _logger.LogWarning("StartLiveUpdatesAsync (with ApiEndpointId) already running. Skipping...");
                return;
            }

            _logger.LogInformation("Starting StartLiveUpdatesAsync with IntervalMinutes={IntervalMinutes}, ApiEndpointId={ApiEndpointId}",
                intervalMinutes, apiEndpointId);
            _isRunning = true;

            try
            {
                if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
                {
                    _logger.LogWarning("Live updates are already running.");
                    return;
                }

                _cancellationTokenSource = new CancellationTokenSource();

                while (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    var currentTime = DateTime.Now;
                    var endTime = new DateTime(
                        currentTime.Year,
                        currentTime.Month,
                        currentTime.Day,
                        currentTime.Hour,
                        (currentTime.Minute / intervalMinutes) * intervalMinutes,
                        0);
                    var startTime = endTime.AddMinutes(-intervalMinutes);

                    _logger.LogDebug("Fetching live events for StartTime={StartTime}, EndTime={EndTime}, ApiEndpointId={ApiEndpointId}",
                        startTime, endTime, apiEndpointId);

                    var liveEvents = await _eventRepository.GetLiveEventsAsync(startTime, endTime, intervalMinutes, apiEndpointId);

                    _logger.LogInformation("Live events fetched: {Count}", liveEvents.Count);

                    await SendLiveEventUpdatesAsync(liveEvents);

                    var delayTime = endTime.AddMinutes(intervalMinutes) - DateTime.Now;
                    if (delayTime.TotalMilliseconds > 0)
                    {
                        _logger.LogDebug("Waiting for next interval: {Delay} ms", delayTime.TotalMilliseconds);
                        await Task.Delay(delayTime, _cancellationTokenSource.Token);
                    }
                }
            }
            catch (TaskCanceledException)
            {
                _logger.LogInformation("Live updates (with ApiEndpointId) stopped.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in live updates (with ApiEndpointId).");
            }
            finally
            {
                _isRunning = false;
                _logger.LogInformation("Live updates (with ApiEndpointId) have stopped.");
            }
        }

        public void StopLiveUpdates()
        {
            _cancellationTokenSource?.Cancel();
            _logger.LogInformation("Live updates stopped.");
        }

        // Tilføjer et event til databasen
        public async Task CreateEventAsync(SystemEvent systemEvent)
        {
            try
            {
                await _eventRepository.AddAsync(systemEvent);
                _logger.LogInformation("Event created with ID: {Id}", systemEvent.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating event.");
                throw;
            }
        }

        // Sender live data via SignalR (uændret)
        private async Task SendLiveEventUpdatesAsync(List<LiveDataServiceModel> liveEvents)
        {
            var distinctLiveEvents = liveEvents
                .GroupBy(e => new { e.IntervalStart, e.Type })
                .Select(g => g.First())
                .ToList();

            foreach (var liveEvent in distinctLiveEvents)
            {
                try
                {
                    _logger.LogDebug($"Sending update: IntervalStart={liveEvent.IntervalStart}, Type={liveEvent.Type}, Count={liveEvent.Count}");
                    await _notificationService.NotifySystemEventDTOAsync(new SystemSignalRDTO
                    {
                        IntervalStart = liveEvent.IntervalStart,
                        Type = liveEvent.Type,
                        Count = liveEvent.Count,
                        ApiEndpointId = liveEvent.ApiEndpointId,
                        SystemConnectorName = liveEvent.SystemConnectorName
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error sending live event update: IntervalStart={liveEvent.IntervalStart}, Type={liveEvent.Type}");
                }
            }
        }
    }
}
