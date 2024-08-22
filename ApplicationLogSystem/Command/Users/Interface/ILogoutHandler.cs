using ApplicationLogSystem.Command.Users.Logout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.Users.Interface
{
    public interface ILogoutHandler
    {
        void Handle(LogoutCommand command);
    }
}
