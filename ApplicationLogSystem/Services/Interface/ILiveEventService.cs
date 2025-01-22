using DomainLogSystem.Models;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.Interface
{
    public interface ILiveEventService
    {
        // Creates a new event (if needed)
        Task CreateEventAsync(SystemEvent systemEvent);

        // Start a loop for the given interval + endpoint
        Task StartLiveUpdatesAsync(int intervalMinutes, int? apiEndpointId);

        // For legacy calls, e.g. if you only pass interval
        Task StartLiveUpdatesAsync(int intervalMinutes);

        // Stop a specific loop
        void StopLiveUpdates(int intervalMinutes, int? apiEndpointId);

        // Optionally stop all loops
        void StopAllLiveUpdates();
    }
}
