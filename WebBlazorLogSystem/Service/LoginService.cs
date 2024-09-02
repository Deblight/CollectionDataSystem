using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WebBlazorLogSystem.Models;
using ApplicationLogSystem.Services;

namespace WebBlazorLogSystem.Service
{
    public class LoginService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthenticationStateProvider _authStateProvider;

        public LoginService(HttpClient httpClient, AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _authStateProvider = authStateProvider;
        }

        public async Task<string> LoginAsync(LoginModel loginModel)
        {
            var response = await _httpClient.PostAsJsonAsync("api/User/Login", loginModel);
            if (response.IsSuccessStatusCode)
            {
                var token = await response.Content.ReadAsStringAsync();

                if (_authStateProvider is CustomAuthenticationStateProvider customAuthStateProvider)
                {
                    customAuthStateProvider.MarkUserAsAuthenticated(token);
                }

                return "Login successful!";
            }
            else
            {
                return "Login failed. Please check your credentials.";
            }
        }
    }
}
