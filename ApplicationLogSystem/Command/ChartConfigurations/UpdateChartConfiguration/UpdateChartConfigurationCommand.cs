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
        public string ChartType { get; set; }  // E.g., Line, Bar, Pie
        public string Title { get; set; }
        public string Interval { get; set; }  // E.g., Custom, Semi, Live
        public string Size { get; set; }
        public int UserId { get; set; }
        public int Api { get; set; }
        public int Type { get; set; }



        public UpdateChartConfigurationCommand(int chartConfigurationId, string title, string chartType, string mode, string interval, string size, int userId, int api, int type)
        {
            ChartConfigurationId = chartConfigurationId;
            Title = title;
            ChartType = chartType;
            Interval = interval;
            Size = size;
            UserId = UserId;
            Api = api;
            Type = type;
        }
    }
}
