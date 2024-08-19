using ApplicationLogSystem.Queries.Users.Interface;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationLogSystem.IRepository;

namespace ApplicationLogSystem.Queries.Users.GetAllUsers
{
    public class GetAllUsersQueryHandler : IGetAllUsersHandler
    {
        private readonly IUserRepository _userRepository;

        public GetAllUsersQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IEnumerable<User> Handle(GetAllUsersQuery query)
        {
            return _userRepository.GetAll(query);
        }
    }
}
