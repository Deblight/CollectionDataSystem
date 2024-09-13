using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using WebBlazorLogSystem.Models;
using WebBlazorLogSystem.Service.ServiceInterface;

namespace WebBlazorLogSystem.Service.Diagrams.LogsofSystem
{
    public class SignalRService : ISignalRService
    {
        private HubConnection _hubConnection;
        private readonly NavigationManager _navigationManager;

        public SignalRService(NavigationManager navigationManager)
        {
            _navigationManager = navigationManager;
        }

        public async Task InitializeSignalRConnection()
        {
            try
            {
                if (_hubConnection == null)
                {
                    _hubConnection = new HubConnectionBuilder()
                        .WithUrl(_navigationManager.ToAbsoluteUri("https://localhost:7173/loghub"))  // Use plain URL without token
                        .Build();

                    await _hubConnection.StartAsync();
                    Console.WriteLine("SignalR connection started successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing SignalR connection: {ex.Message}");
            }
        }

        public async Task StopSignalRConnection()
        {
            try
            {
                if (_hubConnection != null)
                {
                    await _hubConnection.DisposeAsync();
                    _hubConnection = null;
                    Console.WriteLine("SignalR connection stopped.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error stopping SignalR connection: {ex.Message}");
            }
        }

        public void OnReceiveLogUpdate(Action<LogModel> logUpdateHandler)
        {
            try
            {
                _hubConnection.On<LogModel>("ReceiveLogUpdate", logUpdateHandler);
                Console.WriteLine("Subscribed to log updates.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error subscribing to log updates: {ex.Message}");
            }
        }
    }

}
