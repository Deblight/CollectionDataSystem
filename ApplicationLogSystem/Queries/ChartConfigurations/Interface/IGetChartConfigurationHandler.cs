using ApplicationLogSystem.Queries.ChartConfigurations.GetChartConfiguration;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.ChartConfigurations.Interface
{
    public interface IGetChartConfigurationHandler
    {
        Task<ChartConfiguration> Handle(GetChartConfigurationCommand command);
    }
}
