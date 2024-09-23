using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using ApplicationLogSystem.Services.Interface;

namespace ApplicationLogSystem.Services
{
    public class CustomHttpClientHandler : DelegatingHandler
    {
        private readonly ICustomAuthenticationStateProvider _authProvider;

        public CustomHttpClientHandler(ICustomAuthenticationStateProvider authProvider)
        {
            _authProvider = authProvider;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _authProvider.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
