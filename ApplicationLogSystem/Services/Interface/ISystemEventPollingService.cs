using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationLogSystem.Services;
namespace ApplicationLogSystem.Services.Interface
{
    public interface ISystemEventPollingService
    {
        Task StartPollingAsync();
    }
}
