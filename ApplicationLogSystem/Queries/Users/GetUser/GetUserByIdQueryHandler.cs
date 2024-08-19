using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Queries.Users.Interface;

namespace ApplicationLogSystem.Queries.Users.GetUser
{
    public class GetUserByIdQueryHandler : IGetUserHandler
    {
        private readonly IUserRepository _userRepository;

        public GetUserByIdQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User Handle(GetUserByIdQuery query)
        {
            return _userRepository.GetById(query.UserId);
        }
    }
}
