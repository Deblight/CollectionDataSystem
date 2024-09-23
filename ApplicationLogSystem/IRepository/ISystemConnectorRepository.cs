using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.IRepository
{
    public interface ISystemConnectorRepository
    {
        Task AddAsync(SystemConnector systemConnector);
        Task<SystemConnector> GetByIdAsync(int systemId);
        Task<List<SystemConnector>> GetAllAsync(); // Tilføj denne metode
        Task UpdateAsync(SystemConnector systemConnector);
        Task DeleteAsync(SystemConnector systemConnector);
    }
}
