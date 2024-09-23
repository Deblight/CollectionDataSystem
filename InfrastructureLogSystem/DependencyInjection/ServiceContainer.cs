using Microsoft.Extensions.DependencyInjection;
using InfrastructureLogSystem.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ApplicationLogSystem.IRepository;
using InfrastructureLogSystem.Repository;
using ApplicationLogSystem.Command.Users.CreateUser;
using ApplicationLogSystem.Command.Users.UpdateUser;
using ApplicationLogSystem.Command.Users.DeleteUser;
using ApplicationLogSystem.Command.Users.Login; // Tilføj dette for at inkludere LoginCommand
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


namespace InfrastructureLogSystem.DependencyInjection
{
    public static class ServiceContainer
    {
        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Registrer DbContext
            services.AddDbContext<DBContextModels>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.MigrationsAssembly("InfrastructureLogSystem")));

            // Registrer HttpClient for API-kald

            services.AddHttpClient<ILogRepository, LogRepository>();

            // Registrer JwtSettings
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

            // Registrer repository
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ILogRepository, LogRepository>();
            services.AddScoped<IChartConfigurationRepository, ChartConfigurationRepository>();

            // Registrer command handlers
            services.AddScoped<ICreateUserHandler, CreateUserCommandHandler>();
            services.AddScoped<IUpdateUserHandler, UpdateUserCommandHandler>();
            services.AddScoped<IDeleteUserHandler, DeleteUserCommandHandler>();
            services.AddScoped<ILoginHandler, LoginCommandHandler>();
            services.AddScoped<ILogoutHandler, LogoutCommandHandler>();
            // Registrer query handlers
            services.AddScoped<IGetAllUsersHandler, GetAllUsersQueryHandler>();
            services.AddScoped<IGetUserHandler, GetUserByIdQueryHandler>();
            services.AddScoped<IGetUserCreationStatisticsHandler, GetUserCreationStatisticsQueryHandler>();

            services.AddScoped<ICreateChartConfigurationHandler, CreateChartConfigurationCommandHandler>();
            services.AddScoped<IUpdateChartConfigurationHandler, UpdateChartConfigurationCommandHandler>();  // Add Update handler
            services.AddScoped<IDeleteChartConfigurationHandler, DeleteChartConfigurationCommandHandler>();  // Add Delete handler
            services.AddScoped<IGetChartConfigurationHandler, GetChartConfigurationCommandHandler>();
            services.AddScoped<IGetAllChartConfigurationsHandler, GetAllChartConfigurationsCommandHandler>();



            services.AddScoped<ICreateLogHandler<CreateLogCommand, int>, CreateLogCommandHandler>();
            services.AddScoped<IErrorandWarningLoggingService, ErrorandWarningLoggingService>();
            services.AddScoped<IEventLoggingService, EventLoggingService>();

            // Registrer Log query handlers
            services.AddScoped<IGetAllLogsQueryHandler<IEnumerable<Log>>, GetAllLogsQueryHandler>();
            services.AddScoped<IGetLogQueryHandler<GetLogQuery, Log>, GetLogQueryHandler>();
            services.AddScoped<ISomeDatabaseService, SomeDatabaseService>();

            // SignalR
            services.AddScoped<INotificationService, SignalRNotificationService>();



        }
    }

}