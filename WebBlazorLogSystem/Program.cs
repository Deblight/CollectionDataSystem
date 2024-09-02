using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WebBlazorLogSystem;
using ApplicationLogSystem.Services;
using ApplicationLogSystem.Services.Interface;
using Microsoft.AspNetCore.Components.Authorization;
using WebBlazorLogSystem.Service;


var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient for API calls
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7173/") });
builder.Services.AddScoped<LogoutService>();
builder.Services.AddScoped<LoginService>();

// Register CustomAuthenticationStateProvider
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddScoped<ICustomAuthenticationStateProvider, CustomAuthenticationStateProvider>();

// Add Bootstrap
builder.Services.AddBlazorBootstrap();

// Add Authorization
builder.Services.AddAuthorizationCore();

await builder.Build().RunAsync();
