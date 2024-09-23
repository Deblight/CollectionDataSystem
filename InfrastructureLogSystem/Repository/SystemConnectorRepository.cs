using ApplicationLogSystem.IRepository; // Reference til interface
using DomainLogSystem.Models; // Reference til domain-modeller
using InfrastructureLogSystem.DataContext; // Reference til DbContext
using Microsoft.EntityFrameworkCore; // For databasefunktioner
using System.Threading.Tasks;

namespace InfrastructureLogSystem.Repository
{
    public class SystemConnectorRepository : ISystemConnectorRepository
    {
        private readonly DBContextModels _context;

        public SystemConnectorRepository(DBContextModels context)
        {
            _context = context;
        }

        public async Task AddAsync(SystemConnector systemConnector)
        {
            await _context.SystemConnectors.AddAsync(systemConnector);
            await _context.SaveChangesAsync();
        }

        public async Task<SystemConnector> GetByIdAsync(int systemId)
        {
            return await _context.SystemConnectors.FindAsync(systemId);
        }

        public async Task<List<SystemConnector>> GetAllAsync() // Implementering af GetAllAsync
        {
            return await _context.SystemConnectors.ToListAsync();
        }

        public async Task UpdateAsync(SystemConnector systemConnector)
        {
            _context.SystemConnectors.Update(systemConnector);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(SystemConnector systemConnector)
        {
            _context.SystemConnectors.Remove(systemConnector);
            await _context.SaveChangesAsync();
        }
    }
}
