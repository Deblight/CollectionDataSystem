using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models;
using System;
using System.Diagnostics; // For Stopwatch

namespace ApplicationLogSystem.Command.Users.Logout
{
    public class LogoutCommandHandler : ILogoutHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IEventLoggingService _eventLoggingService;

        public LogoutCommandHandler(IUserRepository userRepository, IEventLoggingService eventLoggingService)
        {
            _userRepository = userRepository;
            _eventLoggingService = eventLoggingService;
        }

        public void Handle(LogoutCommand command)
        {
            // Start tidstagningen for at måle responstiden
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var user = _userRepository.GetById(command.UserId);
                if (user == null)
                {
                    throw new ArgumentException($"User with ID {command.UserId} does not exist.");
                }

                // Stop tidstagningen og beregn responstiden
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                // Log the successful logout event with response time
                _eventLoggingService.LogEventAsync(
                    title: "User Logout",
                    description: $"User {user.Username} logged out successfully.",
                    eventSource: "LogoutCommandHandler",
                    successStatusKey: "OK",
                    category: Log.LogCategory.Event, // Event category
                    stackTrace: null,
                    responseTime: responseTime
                ).Wait();

                // Additional logic for logout (e.g., token revocation) can be placed here
            }
            catch (Exception ex)
            {
                // Stop tidstagningen i tilfælde af en fejl
                stopwatch.Stop();

                // Log the error if needed
                Console.WriteLine($"An error occurred while processing the logout: {ex.Message}");
                throw;
            }
        }
    }
}
