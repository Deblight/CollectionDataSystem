using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Net.Http.Json;
using System.Threading.Tasks;
using WebBlazorLogSystem.Models;
using ApplicationLogSystem.Services;
using Microsoft.AspNetCore.Components;
using System.Security.Claims;

namespace WebBlazorLogSystem.Service
{
    public class LogoutService
    {
        private readonly AuthenticationStateProvider _authStateProvider;
        private readonly NavigationManager _navigation;
        private readonly HttpClient _httpClient;
        private readonly IJSRuntime _jsRuntime;

        public LogoutService(AuthenticationStateProvider authStateProvider, NavigationManager navigation, HttpClient httpClient, IJSRuntime jsRuntime)
        {
            _authStateProvider = authStateProvider;
            _navigation = navigation;
            _httpClient = httpClient;
            _jsRuntime = jsRuntime;
        }

        public async Task LogoutAsync()
        {
            try
            {
                var authState = await _authStateProvider.GetAuthenticationStateAsync();
                var userIdClaim = authState.User.FindFirst(c => c.Type == "nameid");
                if (userIdClaim != null)
                {
                    var logoutCommand = new LogoutCommand { UserId = int.Parse(userIdClaim.Value) };
                    var response = await _httpClient.PostAsJsonAsync("api/User/Logout", logoutCommand);

                    if (response.IsSuccessStatusCode)
                    {
                        if (_authStateProvider is CustomAuthenticationStateProvider customAuthStateProvider)
                        {
                            customAuthStateProvider.MarkUserAsLoggedOut();

                            // Underret om ændringen i authentication state
                            customAuthStateProvider.NotifyUserAuthenticationStateChanged();

                            _navigation.NavigateTo("/login", true);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Logout failed.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during logout: {ex.Message}");
            }
        }
    }

}
