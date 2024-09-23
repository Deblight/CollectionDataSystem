using System.Collections.Generic;
using System.Threading.Tasks;
using WebBlazorLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface IChartConfigurationService
    {
        Task<List<ChartModel>> GetAllChartConfigurations(int userId);
        Task<int> CreateChartConfiguration(ChartModel chartModel);
        Task<bool> UpdateChartConfiguration(int chartConfigurationId, ChartModel chartModel); // Add Update method
        Task<bool> DeleteChartConfiguration(int chartConfigurationId); // Add Delete method
    }
}
