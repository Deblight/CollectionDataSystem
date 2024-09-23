using DomainLogSystem.Models; // Add this to use LogCategory
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.Interface
{
    public interface IEventLoggingService
    {
        Task LogEventAsync(string title, string description, string eventSource, string successStatusKey, Log.LogCategory category, string stackTrace = null, double responseTime = 0);
    }
}
