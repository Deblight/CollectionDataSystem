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

            // Registrer repository
            services.AddScoped<IUserRepository, UserRepository>();

            // Registrer command handlers
            services.AddScoped<ICreateUserHandler, CreateUserCommandHandler>();
            services.AddScoped<IUpdateUserHandler, UpdateUserCommandHandler>();
            services.AddScoped<IDeleteUserHandler, DeleteUserCommandHandler>();

            // Registrer query handlers
            services.AddScoped<IGetAllUsersHandler, GetAllUsersQueryHandler>();
            services.AddScoped<IGetUserHandler, GetUserByIdQueryHandler>();
            services.AddScoped<IGetUserCreationStatisticsHandler, GetUserCreationStatisticsQueryHandler>();
        }
    }

}

