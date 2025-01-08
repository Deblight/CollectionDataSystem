using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.ChartConfigurations.CreateChartConfiguration
{
    public class CreateChartConfigurationCommand 
    {
        public int ChartConfigurationId { get; set; }
        public string ChartType { get; set; }  // E.g., Line, Bar, Pie
        public string Title { get; set; }
        public string Interval { get; set; }  // E.g., Custom, Semi, Live
        public string Size { get; set; }
        public int UserId { get; set; }
        public int Api { get; set; }
        public int Type { get; set; }
      
    }
}
