using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using DomainLogSystem.Models;
using ApplicationLogSystem.Services.Interface; // For ErrorLoggingService
using System.Text.RegularExpressions;

namespace ApplicationLogSystem.Command.Users.CreateUser
{
    public class CreateUserCommandHandler : ICreateUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorLoggingService _errorLoggingService;

        public CreateUserCommandHandler(IUserRepository userRepository, IErrorLoggingService errorLoggingService)
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
        }

        public int Handle(CreateUserCommand command)
        {
            try
            {
                // Tjek om brugernavnet er tomt
                if (string.IsNullOrWhiteSpace(command.Username))
                {
                    throw new ArgumentException("Username is required.");
                }

                // Tjek om email allerede er registreret
                if (_userRepository.IsEmailRegistered(command.Email))
                {
                    throw new ArgumentException("Email is already registered.");
                }

                // Valider Email format og domæne (.dk eller .com)
                if (!Regex.IsMatch(command.Email, @"^[^@\s]+@[^@\s]+\.(dk|com)$"))
                {
                    throw new ArgumentException("Email must be a valid format and end with .dk or .com.");
                }

                // Valider Password (skal indeholde både tal og bogstaver)
                if (!Regex.IsMatch(command.Password, @"^(?=.*[a-zA-Z])(?=.*\d).+$"))
                {
                    throw new ArgumentException("Password must contain both letters and numbers.");
                }

                // Valider PhoneNumber
                if (command.PhoneNumber.Length != 8 || !command.PhoneNumber.All(char.IsDigit))
                {
                    throw new ArgumentException("Phone number must be 8 digits long.");
                }

                var user = new User
                {
                    Username = command.Username,
                    Email = command.Email,
                    PhoneNumber = command.PhoneNumber,
                    Password = command.Password,
                    CreatedDate = DateTime.UtcNow
                };

                return _userRepository.Create(user);
            }
            catch (Exception ex)
            {
                _errorLoggingService.LogErrorAsync(ex, "CreateUserCommandHandler").Wait();
                throw;
            }
        }
    }
}
