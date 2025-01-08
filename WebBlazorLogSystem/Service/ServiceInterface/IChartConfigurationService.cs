using System.Collections.Generic;
using System.Threading.Tasks;
using WebBlazorLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface IChartConfigurationService
    {
        Task<List<ChartConfigurationWeb>> GetAllChartConfigurations(int userId);
        Task<int> CreateChartConfiguration(ChartConfigurationWeb chartModel);
        Task<bool> UpdateChartConfiguration(int chartConfigurationId, ChartConfigurationWeb chartModel); // Add Update method
        Task<bool> DeleteChartConfiguration(int chartConfigurationId); // Add Delete method
    }
}
