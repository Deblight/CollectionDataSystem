using System;
using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models;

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

                // Log en succesfuld sletning som en begivenhed
                _eventLoggingService.LogEventAsync(
                    title: "User Deleted",
                    description: $"User {user.Username} was successfully deleted.",
                    eventSource: "DeleteUserCommandHandler",
                    successStatusKey: "OK", // Bruger statuskoden for en succesfuld sletning
                    category: "Event"
                ).Wait();
            }
            catch (Exception ex)
            {
                // Log fejlen og kast den videre
                _errorLoggingService.LogErrorAsync(ex, "DeleteUserCommandHandler").Wait();
                throw;
            }
        }
    }
}
