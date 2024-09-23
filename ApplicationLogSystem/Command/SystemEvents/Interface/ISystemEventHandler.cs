using ApplicationLogSystem.Command.SystemEvents.SystemEventCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.SystemEvents.Interface
{
    public interface ISystemEventHandler
    {
        Task<int> CreateAsync(SystemEventCommand command);
        Task<bool> UpdateAsync(SystemEventCommand command);
        Task<bool> DeleteAsync(int systemEventId);
    }
}
