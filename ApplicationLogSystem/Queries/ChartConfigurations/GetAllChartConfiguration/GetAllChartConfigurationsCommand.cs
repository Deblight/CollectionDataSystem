using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.ChartConfigurations.GetAllChartConfiguration
{
    public class GetAllChartConfigurationsCommand
    {
        public int UserId { get; set; }

        public GetAllChartConfigurationsCommand(int userId)
        {
            UserId = userId;
        }
    }
}
