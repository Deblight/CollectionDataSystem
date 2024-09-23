using ApplicationLogSystem.Command.ChartConfigurations.DeleteChartConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.ChartConfigurations.Interface
{
    public interface IDeleteChartConfigurationHandler
    {
        Task<bool> Handle(DeleteChartConfigurationCommand command);
    }
}
