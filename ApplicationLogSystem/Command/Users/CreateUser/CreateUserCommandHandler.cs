using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using DomainLogSystem.Models;
using ApplicationLogSystem.Services.Interface; // For ErrorLoggingService og EventLoggingService
using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace ApplicationLogSystem.Command.Users.CreateUser
{
    public class CreateUserCommandHandler : ICreateUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        public CreateUserCommandHandler(IUserRepository userRepository, IErrorandWarningLoggingService errorLoggingService, IEventLoggingService eventLoggingService)
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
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

                // Valider Email format og domæne (.dk eller .com og @)
                if (!Regex.IsMatch(command.Email, @"^[^@\s]+@[^@\s]+\.(dk|com)$"))
                {
                    throw new ArgumentException("Email must be a valid format and end with .dk or .com. remember @!");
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

                // Check om email allerede er registreret
                if (_userRepository.IsEmailRegistered(command.Email))
                {
                    throw new ArgumentException("Email is already registered.");
                }

                // Generer PasswordHash og PasswordSalt
                byte[] passwordHash, passwordSalt;
                CreatePasswordHash(command.Password, out passwordHash, out passwordSalt);

                var user = new User
                {
                    Username = command.Username,
                    Email = command.Email,
                    PhoneNumber = command.PhoneNumber,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt,
                    CreatedDate = DateTime.UtcNow
                };

                var userId = _userRepository.Create(user);

                // Log en succesfuld brugeroprettelse som en begivenhed
                _eventLoggingService.LogEventAsync(
                    title: "User Created",
                    description: $"User {command.Username} was successfully created.",
                    eventSource: "CreateUserCommandHandler",
                    successStatusKey: "Created", // Bruger statuskoden for succesfuld oprettelse
                    category: "Event"
                ).Wait();

                return userId;
            }
            catch (Exception ex)
            {
                _errorLoggingService.LogErrorAsync(ex, "CreateUserCommandHandler").Wait();
                throw;
            }
        }

        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            }
        }
    }
}
