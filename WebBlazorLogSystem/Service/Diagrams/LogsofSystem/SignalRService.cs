using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using WebBlazorLogSystem.Models;
using WebBlazorLogSystem.Service.ServiceInterface;
using System;
using System.Threading.Tasks;
using ApplicationLogSystem.Services.ServiceModel;
using System.Threading;

namespace WebBlazorLogSystem.Service.Diagrams.LogsofSystem
{
    public class SignalRService : ISignalRService
    {
        private HubConnection _hubConnection;
        private readonly NavigationManager _navigationManager;
        // Gør denne nullable da vi ikke nødvendigvis initialiserer den i konstruktoren
        private CancellationTokenSource? _cancellationTokenSource;

        public SignalRService(NavigationManager navigationManager)
        {
            _navigationManager = navigationManager;
        }

        public bool IsConnected => _hubConnection?.State == HubConnectionState.Connected;

        // Event med SystemSignalRDTOUI, som UI bruger
        public event Func<SystemSignalRDTOUI, Task> OnReceiveSystemEventUpdate;

        public async Task<bool> InitializeSignalRConnection()
        {
            try
            {
                Console.WriteLine("[DEBUG] InitializeSignalRConnection called.");

                if (_hubConnection == null)
                {
                    Console.WriteLine("[DEBUG] HubConnection is null. Creating a new connection instance...");

                    // Opret forbindelse til SignalR-hub
                    _hubConnection = new HubConnectionBuilder()
                        .WithUrl(_navigationManager.ToAbsoluteUri("https://localhost:7173/loghub"))
                        .Build();

                    Console.WriteLine("[DEBUG] SignalR HubConnection object created.");

                    // Registrér handler for beskeder fra serveren
                    _hubConnection.On<SystemSignalRDTO>("ReceiveSystemEventDTOUpdate", async (update) =>
                    {
                        // Serialize the update object to JSON
                        var rawJson = System.Text.Json.JsonSerializer.Serialize(update, new System.Text.Json.JsonSerializerOptions
                        {
                            WriteIndented = true // For better readability in logs
                        });

                        // Log the raw JSON payload
                        Console.WriteLine($"[RAW JSON] Received SignalR update:\n{rawJson}");

                        // Proceed with the existing logic
                        if (OnReceiveSystemEventUpdate != null)
                        {
                            var uiUpdate = new SystemSignalRDTOUI
                            {
                                IntervalStart = update.IntervalStart,
                                Type = update.Type,
                                Count = update.Count,
                                ApiEndpointId = update.ApiEndpointId,
                                SystemConnectorName = update.SystemConnectorName
                            };

                            Console.WriteLine($"[DEBUG] Mapped UI update: {System.Text.Json.JsonSerializer.Serialize(uiUpdate)}");
                            await OnReceiveSystemEventUpdate.Invoke(uiUpdate);
                        }
                    });


                    // Håndter lukning af forbindelsen
                    _hubConnection.Closed += async (error) =>
                    {
                        Console.WriteLine($"[DEBUG] SignalR connection closed. Error: {error?.Message}");
                        await Task.Delay(2000);
                        await TryReconnectAsync();
                    };
                }

                // Start forbindelsen, hvis den ikke allerede er aktiv
                if (_hubConnection.State == HubConnectionState.Disconnected)
                {
                    Console.WriteLine("[DEBUG] HubConnection is disconnected. Attempting to start connection...");
                    await _hubConnection.StartAsync();
                    Console.WriteLine("[DEBUG] SignalR connection started successfully.");
                }
                else
                {
                    Console.WriteLine("[DEBUG] HubConnection is already connected.");
                }

                bool isConnected = _hubConnection.State == HubConnectionState.Connected;
                Console.WriteLine($"[DEBUG] Connection state is: {(_hubConnection.State.ToString())}. Connected: {isConnected}");

                return isConnected;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Error initializing SignalR connection: {ex.Message}");
                return false;
            }
        }



        private async Task TryReconnectAsync()
        {
            int retryCount = 0;
            while (_hubConnection.State == HubConnectionState.Disconnected && retryCount < 5)
            {
                try
                {
                    Console.WriteLine("Attempting to reconnect SignalR...");
                    await _hubConnection.StartAsync();
                    Console.WriteLine("Reconnected to SignalR successfully.");
                    break;
                }
                catch (Exception ex)
                {
                    retryCount++;
                    Console.WriteLine($"Reconnect attempt {retryCount} failed: {ex.Message}");
                    await Task.Delay(2000);
                }
            }

            if (_hubConnection.State != HubConnectionState.Connected)
            {
                Console.WriteLine("Failed to reconnect to SignalR after multiple attempts.");
            }
        }

        public async Task StopSignalRConnection()
        {
            if (_hubConnection != null)
            {
                await _hubConnection.DisposeAsync();
                _hubConnection = null;
                Console.WriteLine("SignalR connection stopped.");
            }
        }

        public async Task StartLiveUpdatesAsync(int intervalMinutes)
        {
            Console.WriteLine($"[DEBUG] StartLiveUpdatesAsync called with IntervalMinutes={intervalMinutes}");

            if (!IsConnected)
            {
                Console.WriteLine("[DEBUG] SignalR is not connected. Attempting to reconnect...");
                bool connected = await InitializeSignalRConnection();
                if (!connected)
                {
                    Console.WriteLine("[ERROR] Failed to establish SignalR connection. Live updates cannot start.");
                    return;
                }
                Console.WriteLine("[DEBUG] SignalR connection re-established successfully.");
            }

            try
            {
                Console.WriteLine($"[DEBUG] Sending RequestLiveUpdates with payload: IntervalMinutes={intervalMinutes}");
                await _hubConnection.SendAsync("RequestLiveUpdates", intervalMinutes);
                Console.WriteLine("[DEBUG] Live updates request sent successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] An error occurred while requesting live updates: {ex.Message}");
            }
        }


    }
}
