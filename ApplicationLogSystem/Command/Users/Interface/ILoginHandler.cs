using ApplicationLogSystem.Command.Users.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ApplicationLogSystem.Command.Users.Interface
{
    public interface ILoginHandler
    {
        string Handle(LoginCommand command);
    }
}
