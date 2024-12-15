using ApplicationLogSystem.Services.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.Interface
{
    public interface IFlexibelDateHandler
    {
        Task<List<FlexibelCreatedDate>> GetEventsAsync(
      DateTime startDate,
      DateTime endDate,
      bool useCreatedDateLocal, // True = CreatedDateLocal, False = CreatedDate
      int? apiEndpointId = null);

        Task<List<ApiEndpoint>> GetApiEndpointsAsync();


    }
}
