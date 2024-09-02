using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.Interface
{
    public interface IEventLoggingService
    {
        Task LogEventAsync(string title, string description, string eventSource, string successStatusKey, int category, string stackTrace = null, double responseTime = 0);
    }
}
