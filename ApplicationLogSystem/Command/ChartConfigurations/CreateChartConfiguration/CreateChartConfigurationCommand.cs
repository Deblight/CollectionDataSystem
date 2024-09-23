using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.ChartConfigurations.CreateChartConfiguration
{
    public class CreateChartConfigurationCommand 
    {
        public string ChartType { get; set; }
        public string Title { get; set; }
        public string Mode { get; set; }
    
        public int UserId { get; set; }
    }
}
