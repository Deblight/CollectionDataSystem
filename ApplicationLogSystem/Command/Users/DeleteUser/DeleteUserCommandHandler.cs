using System;
using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models;
using System.Diagnostics;

namespace ApplicationLogSystem.Command.Users.DeleteUser
{
    public class DeleteUserCommandHandler : IDeleteUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        public DeleteUserCommandHandler(IUserRepository userRepository, IErrorandWarningLoggingService errorLoggingService, IEventLoggingService eventLoggingService)
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public void Handle(DeleteUserCommand command)
        {
            // Start tidstagningen for at måle responstiden
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Kontrollér om brugeren eksisterer
                User user = _userRepository.GetById(command.UserId);
                if (user == null)
                {
                    throw new ArgumentException($"User with ID {command.UserId} does not exist.");
                }

                // Slet brugeren hvis den findes
                _userRepository.Delete(command.UserId);

                // Stop tidstagningen og beregn responstiden
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                // Log en succesfuld sletning som en begivenhed med responstid
                _eventLoggingService.LogEventAsync(
                    title: "User Deleted",
                    description: $"User {user.Username} was successfully deleted.",
                    eventSource: "DeleteUserCommandHandler",
                    successStatusKey: "OK", // Bruger statuskoden for en succesfuld sletning
                    category: Log.LogCategory.Event, // Event category
                    responseTime: responseTime
                ).Wait();
            }
            catch (Exception ex)
            {
                stopwatch.Stop(); // Stop tidstagningen, hvis der opstår en fejl

                // Log fejlen og kast den videre
                _errorLoggingService.LogErrorAsync(ex, "DeleteUserCommandHandler", stopwatch.Elapsed.TotalMilliseconds).Wait();
                throw;
            }
        }
    }
}
