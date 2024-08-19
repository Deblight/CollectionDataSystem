using ApplicationLogSystem.Queries.Users.GetUser;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.Users.Interface
{
    public interface IGetUserHandler
    {
        User Handle(GetUserByIdQuery query);  // Justeret for at matche din handler
    }
}
