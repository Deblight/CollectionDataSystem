using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.Services.ServiceModel;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class SystemEventPollingService : ISystemEventPollingService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private int _lastSystemEventId = 0;
    private DateTime _lastPollingTime = DateTime.UtcNow;
    private bool _isPollingActive = false;

    public SystemEventPollingService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    // Method to fetch historical data
    public async Task<List<SystemSignalRDTO>> FetchHistoricalDataAsync(DateTime startDate, DateTime endDate)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IPullingRepository>();

            // Fetch historical data from repository
            var historicalEvents = await repository.GetEventsByPeriodAsync(startDate, endDate);
            return historicalEvents;
        }
    }

    // Polling loop method for real-time data
    private async Task PollingLoop()
    {
        while (_isPollingActive)
        {
            try
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var repository = scope.ServiceProvider.GetRequiredService<IPullingRepository>();
                    var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                    var eventsSinceLastPoll = await repository.GetSystemEventsSinceIdAsync(
                        _lastSystemEventId,
                        _lastPollingTime,
                        DateTime.UtcNow
                    );

                    if (eventsSinceLastPoll != null && eventsSinceLastPoll.Any())
                    {
                        foreach (var systemEvent in eventsSinceLastPoll)
                        {
                            await notificationService.NotifySystemEventCreatedAsync(systemEvent);
                            _lastSystemEventId = systemEvent.SystemEventId;
                            _lastPollingTime = systemEvent.CreatedDateLocal;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during polling: {ex.Message}");
            }

            // Poll every minute
            await Task.Delay(60000);
        }
    }

    // Public method to start polling
    public Task StartPollingAsync()
    {
        if (!_isPollingActive)
        {
            _isPollingActive = true;
            Task.Run(async () => await PollingLoop());
        }
        else
        {
            Console.WriteLine("Polling is already active.");
        }
        return Task.CompletedTask;
    }
}
