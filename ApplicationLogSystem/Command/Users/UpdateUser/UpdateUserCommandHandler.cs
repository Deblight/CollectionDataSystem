using DomainLogSystem.Models;
using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using System;
using System.Text.RegularExpressions;

namespace ApplicationLogSystem.Command.Users.UpdateUser
{
    public class UpdateUserCommandHandler : IUpdateUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorLoggingService _errorLoggingService;

        public UpdateUserCommandHandler(IUserRepository userRepository, IErrorLoggingService errorLoggingService)
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
        }

        public void Handle(UpdateUserCommand command)
        {
            try
            {
                // Valider Email
                if (!Regex.IsMatch(command.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    throw new ArgumentException("Invalid email format");
                }

                // Valider PhoneNumber
                if (command.PhoneNumber.Length != 8 || !command.PhoneNumber.All(char.IsDigit))
                {
                    throw new ArgumentException("Phone number must be 8 digits long.");
                }

                var user = _userRepository.GetById(command.UserId);

                // Kontrollér om brugeren eksisterer
                if (user == null)
                {
                    throw new ArgumentException($"User with ID {command.UserId} does not exist.");
                }

                // Opdater brugerdata
                user.Username = command.Username;
                user.Email = command.Email;
                user.PhoneNumber = command.PhoneNumber;
                user.Password = command.Password;

                _userRepository.Update(user);
            }
            catch (Exception ex)
            {
                // Log fejlen og kast den videre
                _errorLoggingService.LogErrorAsync(ex, "UpdateUserCommandHandler").Wait();
                throw;
            }
        }
    }
}
