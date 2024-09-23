using ApplicationLogSystem.Services.ServiceModel; // For TokenResponse
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.Interface
{
    public interface ISystemConnectorService
    {
        // Authenticate and get a token response from the external system
        Task<TokenResponse> AuthenticateAsync(string apiEndpoint, string authentication);

        // Get data from the external system using the token
        Task<string> GetDataAsync(string apiEndpoint, string token);

        // Renew the token
        Task<TokenResponse> RenewTokenAsync(string apiEndpoint, string currentToken);

        // Fetch logs from the external system and store them in the database
        Task FetchAndStoreLogsAsync(int systemConnectorId);
    }
}
