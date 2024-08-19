using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;

namespace ApplicationLogSystem.Command.Users.DeleteUser
{
    public class DeleteUserCommandHandler : IDeleteUserHandler
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void Handle(DeleteUserCommand command)
        {
            _userRepository.Delete(command.UserId);
        }
    }
}
