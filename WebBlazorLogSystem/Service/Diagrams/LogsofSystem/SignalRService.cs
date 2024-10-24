using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using WebBlazorLogSystem.Models;
using WebBlazorLogSystem.Service.ServiceInterface;

public class SignalRService : ISignalRService
{
    private HubConnection _hubConnection;
    private readonly NavigationManager _navigationManager;

    public SignalRService(NavigationManager navigationManager)
    {
        _navigationManager = navigationManager;
    }

    public bool IsConnected => _hubConnection?.State == HubConnectionState.Connected;

    public async Task<bool> InitializeSignalRConnection()
    {
        try
        {
            if (_hubConnection == null)
            {
                _hubConnection = new HubConnectionBuilder()
                    .WithUrl(_navigationManager.ToAbsoluteUri("https://localhost:7173/loghub"))
                    .Build();
            }

            if (_hubConnection.State == HubConnectionState.Disconnected)
            {
                await _hubConnection.StartAsync();
                Console.WriteLine("SignalR connection started successfully.");
            }

            return _hubConnection.State == HubConnectionState.Connected;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing SignalR connection: {ex.Message}");
            return false;
        }
    }


    public async Task RequestHistoricalData(DateTime startDate, DateTime endDate)
    {
        if (_hubConnection != null && _hubConnection.State == HubConnectionState.Connected)
        {
            await _hubConnection.InvokeAsync("FetchHistoricalData", startDate, endDate);
            Console.WriteLine("SignalR: Request for historical data sent.");
        }
        else
        {
            Console.WriteLine("SignalR connection is not established.");
        }
    }



    public void OnReceiveSystemEventUpdate(Action<SystemSignalRDTOUI> eventUpdateHandler)
    {
        _hubConnection.On<SystemSignalRDTOUI>("ReceiveSystemEventUpdate", eventUpdateHandler);
    }

    public void OnReceiveHistoricalData(Action<List<SystemSignalRDTOUI>> historicalDataHandler)
    {
        _hubConnection.On<List<SystemSignalRDTOUI>>("ReceiveHistoricalData", (data) =>
        {
            // Log for at bekræfte, at dataene modtages korrekt
            Console.WriteLine($"Client: Received {data.Count} historical events.");
            historicalDataHandler(data);
        });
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
}
