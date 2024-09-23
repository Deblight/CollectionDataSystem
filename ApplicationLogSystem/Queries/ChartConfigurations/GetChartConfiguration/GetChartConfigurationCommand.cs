using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.ChartConfigurations.GetChartConfiguration
{
    public class GetChartConfigurationCommand
    {
        public int ChartConfigurationId { get; set; }

        public GetChartConfigurationCommand(int chartConfigurationId)
        {
            ChartConfigurationId = chartConfigurationId;
        }
    }
}
