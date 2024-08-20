using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.Interface
{
 
        public interface IErrorLoggingService
        {
            Task LogErrorAsync(Exception ex, string eventSource);
        }
    
}
