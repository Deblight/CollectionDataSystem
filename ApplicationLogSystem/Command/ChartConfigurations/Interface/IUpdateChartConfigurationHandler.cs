using ApplicationLogSystem.Command.ChartConfigurations.UpdateChartConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.ChartConfigurations.Interface
{
    public interface IUpdateChartConfigurationHandler
    {
        Task<bool> Handle(UpdateChartConfigurationCommand command);
    }
}
