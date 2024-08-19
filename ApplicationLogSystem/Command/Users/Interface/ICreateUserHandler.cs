using ApplicationLogSystem.Command.Users.CreateUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.Users.Interface
{
    public interface ICreateUserHandler
    {
        int Handle(CreateUserCommand command);
    }
}
