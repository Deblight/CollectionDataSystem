using Microsoft.AspNetCore.Components.Authorization;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.Interface
{
    public interface ICustomAuthenticationStateProvider
    {
        Task<AuthenticationState> GetAuthenticationStateAsync();
        void MarkUserAsAuthenticated(string token);
        void MarkUserAsLoggedOut();
        Task<string> GetTokenAsync();
    }
}
