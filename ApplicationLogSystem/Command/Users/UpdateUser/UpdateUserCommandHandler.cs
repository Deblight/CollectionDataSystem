using DomainLogSystem.Models;
using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using System.Text.RegularExpressions;

namespace ApplicationLogSystem.Command.Users.UpdateUser
{
    public class UpdateUserCommandHandler : IUpdateUserHandler
    {
        private readonly IUserRepository _userRepository;

        public UpdateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void Handle(UpdateUserCommand command)
        {
            // Valider Email
            if (!Regex.IsMatch(command.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Invalid email format");
            }

            // Valider PhoneNumber
            if (command.PhoneNumber.Length != 8 || !command.PhoneNumber.All(char.IsDigit))
            {
                throw new ArgumentException("Phone number must be 8 digits long");
            }

            var user = new User
            {
                UserId = command.UserId,
                Username = command.Username,
                Email = command.Email,
                PhoneNumber = command.PhoneNumber,
                Password = command.Password
            };

            _userRepository.Update(user);
        }
    }
}
