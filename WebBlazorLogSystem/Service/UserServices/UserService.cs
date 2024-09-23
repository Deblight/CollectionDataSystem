using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WebBlazorLogSystem.Models;
using WebBlazorLogSystem.Service.ServiceInterface;
using System.Collections.Generic;
using DomainLogSystem.Models;

namespace WebBlazorLogSystem.Service.UserServices
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<User>> GetUsersAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<User>>("https://localhost:7173/api/User/GetAll");
                return response ?? new List<User>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching users: {ex.Message}");
                return new List<User>();
            }
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<User>($"https://localhost:7173/api/User/Get/{id}");
                return response ?? null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching user by id: {ex.Message}");
                return null;
            }
        }

        public async Task<int> CreateUserAsync(CreateUserWeb newUser)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("https://localhost:7173/api/User/Create", newUser);
                if (response.IsSuccessStatusCode)
                {
                    var userId = await response.Content.ReadFromJsonAsync<int>();
                    return userId;
                }
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating user: {ex.Message}");
                return 0;
            }
        }

        public async Task<bool> UpdateUserAsync(int id, UpdateUserWeb updateUser)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"https://localhost:7173/api/User/Update/{id}", updateUser);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating user: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"https://localhost:7173/api/User/Delete/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting user: {ex.Message}");
                return false;
            }
        }
    }
}
