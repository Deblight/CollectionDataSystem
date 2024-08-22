using DomainLogSystem.Models;
using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using System;
using System.Text.RegularExpressions;
using System.Security.Cryptography;

namespace ApplicationLogSystem.Command.Users.UpdateUser
{
    public class UpdateUserCommandHandler : IUpdateUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        public UpdateUserCommandHandler(IUserRepository userRepository, IErrorandWarningLoggingService errorLoggingService, IEventLoggingService eventLoggingService)
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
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

                // Hvis en ny adgangskode leveres, opdater PasswordHash og PasswordSalt
                if (!string.IsNullOrEmpty(command.Password))
                {
                    byte[] passwordHash, passwordSalt;
                    CreatePasswordHash(command.Password, out passwordHash, out passwordSalt);
                    user.PasswordHash = passwordHash;
                    user.PasswordSalt = passwordSalt;
                }

                _userRepository.Update(user);

                // Log opdateringen som en event
                _eventLoggingService.LogEventAsync(
                    title: "User Updated",
                    description: $"User {user.Username} was successfully updated.",
                    eventSource: "UpdateUserCommandHandler",
                    successStatusKey: "OK", // Bruger statuskoden for en succesfuld opdatering
                    category: "Event"
                ).Wait();
            }
            catch (Exception ex)
            {
                // Log fejlen og kast den videre
                _errorLoggingService.LogErrorAsync(ex, "UpdateUserCommandHandler").Wait();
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
