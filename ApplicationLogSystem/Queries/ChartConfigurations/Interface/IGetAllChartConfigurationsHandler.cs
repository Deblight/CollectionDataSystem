using ApplicationLogSystem.Queries.ChartConfigurations.GetAllChartConfiguration;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.ChartConfigurations.Interface
{
    public interface IGetAllChartConfigurationsHandler
    {
        Task<List<ChartConfiguration>> Handle(GetAllChartConfigurationsCommand command);
    }
}
