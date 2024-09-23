using WebBlazorLogSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using DomainLogSystem.Models;

namespace WebBlazorLogSystem.Service.ServiceInterface
{
    public interface IUserService
    {
        Task<List<User>> GetUsersAsync();
        Task<User> GetUserByIdAsync(int id);
        Task<int> CreateUserAsync(CreateUserWeb newUser);
        Task<bool> UpdateUserAsync(int id, UpdateUserWeb updateUser);
        Task<bool> DeleteUserAsync(int id);
    }
}
