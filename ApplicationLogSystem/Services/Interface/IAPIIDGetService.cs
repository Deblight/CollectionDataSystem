using ApplicationLogSystem.Services.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.Interface
{
    public interface IAPIIDGetService
    {
        Task InitializeApiEndpointsAsync();
        List<ApiEndpoint> GetCachedApiEndpoints();
    }
}
