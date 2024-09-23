using ApplicationLogSystem.Queries.SystemConnector.SystemConnectorQueries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.SystemConnector.Interface
{
    public interface ISystemConnectorQuery
    {
        Task<SystemConnectorQuery> GetByIdAsync(int systemId);
        Task<List<SystemConnectorQuery>> GetAllAsync();
    }
}
