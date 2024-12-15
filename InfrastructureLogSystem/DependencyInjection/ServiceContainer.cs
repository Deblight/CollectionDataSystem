using Microsoft.Extensions.DependencyInjection;
using InfrastructureLogSystem.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ApplicationLogSystem.IRepository;
using InfrastructureLogSystem.Repository;
using ApplicationLogSystem.Command.Users.CreateUser;
using ApplicationLogSystem.Command.Users.UpdateUser;
using ApplicationLogSystem.Command.Users.DeleteUser;
using ApplicationLogSystem.Command.Users.Login;
using ApplicationLogSystem.Queries.Users.GetAllUsers;
using ApplicationLogSystem.Queries.Users.GetUser;
using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.Queries.Users.Interface;
using ApplicationLogSystem.Queries.Users.GetUserTIme;
using ApplicationLogSystem.Command.LogofOwnSystem.CreateLog;
using ApplicationLogSystem.Queries.LogofOwnSystem.GetAllLog;
using ApplicationLogSystem.Queries.LogofOwnSystem.GetLog;
using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Queries.LogofOwnSystem.Interface;
using DomainLogSystem.Models;
using InfrastructureLogSystem.SignalR;
using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.Services;
using System.Net.Http;
using ApplicationLogSystem.Command.Users.Logout;
using Microsoft.AspNetCore.Components.Authorization;
using ApplicationLogSystem.Queries.ChartConfigurations.Interface;
using ApplicationLogSystem.Command.ChartConfigurations.CreateChartConfiguration;
using ApplicationLogSystem.Command.ChartConfigurations.Interface;
using ApplicationLogSystem.Queries.ChartConfigurations.GetAllChartConfiguration;
using ApplicationLogSystem.Queries.ChartConfigurations.GetChartConfiguration;
using ApplicationLogSystem.Command.ChartConfigurations.DeleteChartConfiguration;
using ApplicationLogSystem.Command.ChartConfigurations.UpdateChartConfiguration;
using ApplicationLogSystem.Command.SystemConnectors.Interface;
using ApplicationLogSystem.Command.SystemConnectors.SystemConnectorCommand;
using ApplicationLogSystem.Queries.SystemConnector.Interface;
using ApplicationLogSystem.Queries.SystemConnector.SystemConnectorQueries;
using ApplicationLogSystem.Command.SystemEvents.Interface;
using ApplicationLogSystem.Command.SystemEvents.SystemEventCommands;
using ApplicationLogSystem.Queries.SystemEvents.Interface;
using ApplicationLogSystem.Queries.SystemEvents.SystemEventQueries;
using ApplicationLogSystem.Command.SystemEvents;

namespace InfrastructureLogSystem.DependencyInjection
{
    public static class ServiceContainer
    {
        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Register DbContext
            services.AddDbContext<DBContextModels>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.MigrationsAssembly("InfrastructureLogSystem")));

            // Register HttpClient for API calls
            services.AddHttpClient<ILogRepository, LogRepository>();

            // Register JwtSettings
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

            // Register repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ILogRepository, LogRepository>();
            services.AddScoped<IChartConfigurationRepository, ChartConfigurationRepository>();
            services.AddScoped<ISystemConnectorRepository, SystemConnectorRepository>();
            services.AddScoped<ISystemEventRepository, SystemEventRepository>(); // Register SystemEvent repository

            // Register command handlers
            services.AddScoped<ICreateUserHandler, CreateUserCommandHandler>();
            services.AddScoped<IUpdateUserHandler, UpdateUserCommandHandler>();
            services.AddScoped<IDeleteUserHandler, DeleteUserCommandHandler>();
            services.AddScoped<ILoginHandler, LoginCommandHandler>();
            services.AddScoped<ILogoutHandler, LogoutCommandHandler>();

            // Register query handlers
            services.AddScoped<IGetAllUsersHandler, GetAllUsersQueryHandler>();
            services.AddScoped<IGetUserHandler, GetUserByIdQueryHandler>();
            services.AddScoped<IGetUserCreationStatisticsHandler, GetUserCreationStatisticsQueryHandler>();

            // Register Chart Configuration Handlers
            services.AddScoped<ICreateChartConfigurationHandler, CreateChartConfigurationCommandHandler>();
            services.AddScoped<IUpdateChartConfigurationHandler, UpdateChartConfigurationCommandHandler>();
            services.AddScoped<IDeleteChartConfigurationHandler, DeleteChartConfigurationCommandHandler>();
            services.AddScoped<IGetChartConfigurationHandler, GetChartConfigurationCommandHandler>();
            services.AddScoped<IGetAllChartConfigurationsHandler, GetAllChartConfigurationsCommandHandler>();

            // Register Log Handlers
            services.AddScoped<ICreateLogHandler<CreateLogCommand, int>, CreateLogCommandHandler>();
            services.AddScoped<IErrorandWarningLoggingService, ErrorandWarningLoggingService>();
            services.AddScoped<IEventLoggingService, EventLoggingService>();

            // Register Log query handlers
            services.AddScoped<IGetAllLogsQueryHandler<IEnumerable<Log>>, GetAllLogsQueryHandler>();
            services.AddScoped<IGetLogQueryHandler<GetLogQuery, Log>, GetLogQueryHandler>();
            services.AddScoped<ISomeDatabaseService, SomeDatabaseService>();

            // Register System Connector Handlers
            services.AddScoped<ISystemConnectorHandler, SystemConnectorCommandHandler>();
            services.AddScoped<ISystemConnectorQuery, SystemConnectorQueryHandler>();

            // Register System Event Handlers
            services.AddScoped<ISystemEventHandler, SystemEventCommandHandler>(); // Register command handler
            services.AddScoped<ISystemEventQuery, SystemEventQueryHandler>(); // Register query handler

            // Register Services
            services.AddScoped<ISystemConnectorService, SystemConnectorService>();

            //flexibel data med createddate lokal og createddate
            services.AddScoped<IFlexibelDateHandler, FlexibelDateHandler>();
            services.AddScoped<IAPIIDGetService, APIIDGetService>();

            //pulling of date history
            services.AddScoped<ILiveEventService, LiveEventService>();
            services.AddScoped<ISystemEventServiceApplication, SystemEventServiceApplication>();
            services.AddScoped<INotificationService, SignalRNotificationService>();
          





        }
    }
}
