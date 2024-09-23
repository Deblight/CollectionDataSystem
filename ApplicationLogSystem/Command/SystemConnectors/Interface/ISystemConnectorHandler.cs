using ApplicationLogSystem.Command.SystemConnectors.SystemConnectorCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.SystemConnectors.Interface
{
    public interface ISystemConnectorHandler
    {
        Task<int> CreateAsync(SystemConnectorDetailsCommand command);
        Task<bool> UpdateAsync(SystemConnectorDetailsCommand command);
        Task<bool> DeleteAsync(int systemId);
    }
}
