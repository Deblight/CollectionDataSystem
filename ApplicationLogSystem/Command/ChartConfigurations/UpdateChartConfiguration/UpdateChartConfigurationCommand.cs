using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.ChartConfigurations.UpdateChartConfiguration
{
    public class UpdateChartConfigurationCommand
    {
        public int ChartConfigurationId { get; set; }
        public string Title { get; set; }
        public string ChartType { get; set; }
        public string Mode { get; set; }
       

        public UpdateChartConfigurationCommand(int chartConfigurationId, string title, string chartType, string mode)
        {
            ChartConfigurationId = chartConfigurationId;
            Title = title;
            ChartType = chartType;
            Mode = mode;
           
        }
    }
}
