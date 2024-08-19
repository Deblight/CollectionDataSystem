using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationLogSystem.Queries.Users.GetAllUsers;

namespace ApplicationLogSystem.Queries.Users.Interface
{
    public interface IGetAllUsersHandler
    {
        IEnumerable<User> Handle(GetAllUsersQuery query);
    }
}
