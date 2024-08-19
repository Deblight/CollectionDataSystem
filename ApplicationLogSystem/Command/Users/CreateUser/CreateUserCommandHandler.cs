using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using DomainLogSystem.Models;
using System.Text.RegularExpressions;

namespace ApplicationLogSystem.Command.Users.CreateUser
{
    public class CreateUserCommandHandler : ICreateUserHandler
    {
        private readonly IUserRepository _userRepository;

        public CreateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public int Handle(CreateUserCommand command)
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
                Username = command.Username,
                Email = command.Email,
                PhoneNumber = command.PhoneNumber,
                Password = command.Password,
                CreatedDate = DateTime.UtcNow  // Sætter CreatedDate til det aktuelle tidspunkt
            };

            return _userRepository.Create(user);
        }
    }
}
