using Microsoft.Extensions.DependencyInjection;
using InfrastructureLogSystem.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ApplicationLogSystem.IRepository;
using InfrastructureLogSystem.Repository;
using ApplicationLogSystem.Command.Users.CreateUser;
using ApplicationLogSystem.Command.Users.UpdateUser;
using ApplicationLogSystem.Command.Users.DeleteUser;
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

            // Registrer repository
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ILogRepository, LogRepository>();

            // Registrer command handlers
            services.AddScoped<ICreateUserHandler, CreateUserCommandHandler>();
            services.AddScoped<IUpdateUserHandler, UpdateUserCommandHandler>();
            services.AddScoped<IDeleteUserHandler, DeleteUserCommandHandler>();

            // Registrer query handlers
            services.AddScoped<IGetAllUsersHandler, GetAllUsersQueryHandler>();
            services.AddScoped<IGetUserHandler, GetUserByIdQueryHandler>();
            services.AddScoped<IGetUserCreationStatisticsHandler, GetUserCreationStatisticsQueryHandler>();

            services.AddScoped<ICreateLogHandler<CreateLogCommand, int>, CreateLogCommandHandler>();
            services.AddScoped<IErrorLoggingService, ErrorLoggingService>();

            // Registrer Log query handlers
            services.AddScoped<IGetAllLogsQueryHandler<IEnumerable<Log>>, GetAllLogsQueryHandler>();
            services.AddScoped<IGetLogQueryHandler<GetLogQuery, Log>, GetLogQueryHandler>();
            services.AddScoped<ISomeDatabaseService, SomeDatabaseService>();

            // SignalR
            services.AddScoped<INotificationService, SignalRNotificationService>();
        }
    }
}
