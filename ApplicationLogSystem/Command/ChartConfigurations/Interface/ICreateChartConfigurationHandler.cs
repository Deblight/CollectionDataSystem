using ApplicationLogSystem.Command.ChartConfigurations.CreateChartConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.ChartConfigurations.Interface
{
    public interface ICreateChartConfigurationHandler
    {
        Task<int> Handle(CreateChartConfigurationCommand command);
    }
}
