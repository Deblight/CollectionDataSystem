using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.ChartConfigurations.DeleteChartConfiguration
{
    public class DeleteChartConfigurationCommand
    {
        public int ChartConfigurationId { get; set; }

        public DeleteChartConfigurationCommand(int chartConfigurationId)
        {
            ChartConfigurationId = chartConfigurationId;
        }
    }
}
