using ApplicationLogSystem.Command.Users.UpdateUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.Users.Interface
{
    public interface IUpdateUserHandler
    {
        void Handle(UpdateUserCommand command);
    }
}
