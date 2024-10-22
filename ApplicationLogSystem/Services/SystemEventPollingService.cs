using Microsoft.Extensions.DependencyInjection;
using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.ServiceModel;
using System;
using System.Threading.Tasks;
using ApplicationLogSystem.Command.LogofOwnSystem.Interface;

namespace ApplicationLogSystem.Services
{
    public class SystemEventPollingService : ISystemEventPollingService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private int _lastSystemEventId = 0;
        private DateTime _lastPollingTime = DateTime.UtcNow; // Track the last polling time
        private bool _isPollingActive = false;

        public SystemEventPollingService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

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

        private async Task PollingLoop()
        {
            while (_isPollingActive)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var repository = scope.ServiceProvider.GetRequiredService<ISystemEventRepository>();
                        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                        Console.WriteLine($"Polling: Last known SystemEventId: {_lastSystemEventId}");

                        // Get new events since the last known SystemEventId and within the correct time window
                        var eventsSinceLastPoll = await repository.GetSystemEventsSinceIdAsync(
                            _lastSystemEventId,
                            _lastPollingTime,  // Filter by the time since the last polling
                            DateTime.UtcNow    // Up to the current time
                        );

                        if (eventsSinceLastPoll != null && eventsSinceLastPoll.Any())
                        {
                            foreach (var systemEvent in eventsSinceLastPoll)
                            {
                                Console.WriteLine($"Event from DB: ID={systemEvent.SystemEventId}, Time={systemEvent.CreatedDateLocal}");

                                // Notify SignalR clients of the new event
                                await notificationService.NotifySystemEventCreatedAsync(systemEvent);

                                // Update the last known event ID and polling time
                                _lastSystemEventId = systemEvent.SystemEventId;
                                _lastPollingTime = systemEvent.CreatedDateLocal;
                            }
                        }
                        else
                        {
                            Console.WriteLine("No new events detected.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during polling: {ex.Message}");
                }

                // Poll every second
                await Task.Delay(1000);
            }
        }

        public void StopPolling()
        {
            _isPollingActive = false;
            Console.WriteLine("Polling stopped.");
        }
    }

}
