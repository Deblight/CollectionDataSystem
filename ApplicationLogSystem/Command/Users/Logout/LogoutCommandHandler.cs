using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using System;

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
            try
            {
                var user = _userRepository.GetById(command.UserId);
                if (user == null)
                {
                    throw new ArgumentException($"User with ID {command.UserId} does not exist.");
                }

                // Log the successful logout event
                _eventLoggingService.LogEventAsync(
                    title: "User Logout",
                    description: $"User {user.Username} logged out successfully.",
                    eventSource: "LogoutCommandHandler",
                    successStatusKey: "OK",
                    category: "Event"
                ).Wait();

                // Additional logic for logout (e.g., token revocation) can be placed here
            }
            catch (Exception ex)
            {
                // Log the error if needed
                Console.WriteLine($"An error occurred while processing the logout: {ex.Message}");
                throw;
            }
        }
    }
}
