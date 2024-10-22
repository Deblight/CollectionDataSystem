using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WebBlazorLogSystem;
using ApplicationLogSystem.Services;
using ApplicationLogSystem.Services.Interface;
using Microsoft.AspNetCore.Components.Authorization;
using WebBlazorLogSystem.Service;
using WebBlazorLogSystem.Service.Diagrams.LogsofSystem;
using WebBlazorLogSystem.Service.ServiceInterface;
using WebBlazorLogSystem.Service.ChartServices;
using WebBlazorLogSystem.Service.UserServices;
using WebBlazorLogSystem.Service.Diagrams.SystemEventServices;
using ApplicationLogSystem.IRepository;
using InfrastructureLogSystem.Repository;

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

// Service Builder
builder.Services.AddScoped<ILogService, LogService>();
builder.Services.AddScoped<ISignalRService, SignalRService>();
builder.Services.AddScoped<IChartConfigurationService, ChartConfigurationService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISystemEventService, SystemEventService>();
builder.Services.AddScoped<IPullingService, PullingService>();


// Add BootstrapBlazor
builder.Services.AddBootstrapBlazor();

// Add Authorization
builder.Services.AddAuthorizationCore();

// Add SignalR
await builder.Build().RunAsync();
