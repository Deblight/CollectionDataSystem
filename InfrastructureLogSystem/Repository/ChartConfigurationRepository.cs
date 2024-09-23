using ApplicationLogSystem.IRepository;
using DomainLogSystem.Models;
using InfrastructureLogSystem.DataContext;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InfrastructureLogSystem.Repository
{
    public class ChartConfigurationRepository : IChartConfigurationRepository
    {
        private readonly DBContextModels _context;

        public ChartConfigurationRepository(DBContextModels context)
        {
            _context = context;
        }

        public async Task<int> AddAsync(ChartConfiguration chartConfiguration)
        {
            _context.ChartConfigurations.Add(chartConfiguration);
            await _context.SaveChangesAsync();
            return chartConfiguration.ChartConfigurationId;
        }

        public async Task UpdateAsync(ChartConfiguration chartConfiguration)
        {
            _context.ChartConfigurations.Update(chartConfiguration);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(ChartConfiguration chartConfiguration)
        {
            _context.ChartConfigurations.Remove(chartConfiguration);
            await _context.SaveChangesAsync();
        }

        public async Task<ChartConfiguration> GetByIdAsync(int chartConfigurationId)
        {
            return await _context.ChartConfigurations
                .FirstOrDefaultAsync(c => c.ChartConfigurationId == chartConfigurationId);
        }

        public async Task<List<ChartConfiguration>> GetByUserIdAsync(int userId)
        {
            return await _context.ChartConfigurations
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }
    }
}
