using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.IRepository
{
    public interface IChartConfigurationRepository
    {
        Task<int> AddAsync(ChartConfiguration chartConfiguration);
        Task UpdateAsync(ChartConfiguration chartConfiguration);
        Task DeleteAsync(ChartConfiguration chartConfiguration);
        Task<ChartConfiguration> GetByIdAsync(int chartConfigurationId);
        Task<List<ChartConfiguration>> GetByUserIdAsync(int userId);
    }

}
