using System;
using System.Threading.Tasks;
using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models;

namespace ApplicationLogSystem.Command.Users.DeleteUser
{
    public class DeleteUserCommandHandler : IDeleteUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorLoggingService _errorLoggingService;

        public DeleteUserCommandHandler(IUserRepository userRepository, IErrorLoggingService errorLoggingService)
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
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
            }
            catch (Exception ex)
            {
                // Log fejl og kast undtagelse
                _errorLoggingService.LogErrorAsync(ex, "DeleteUserCommandHandler").Wait();
                throw;
            }
        }
    }
}
