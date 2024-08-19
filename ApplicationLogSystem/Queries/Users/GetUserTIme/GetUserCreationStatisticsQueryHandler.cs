using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Queries.Users.GetAllUsers;
using ApplicationLogSystem.Queries.Users.GetUserTIme;
using ApplicationLogSystem.Queries.Users.Interface;
using System.Collections.Generic;
using System.Linq;

namespace ApplicationLogSystem.Queries.Users.GetUserTIme
{
    public class GetUserCreationStatisticsQueryHandler : IGetUserCreationStatisticsHandler
    {
        private readonly IUserRepository _userRepository;

        public GetUserCreationStatisticsQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public List<UserCreationData> Handle(GetUserCreationStatisticsQuery query)
        {
            var users = _userRepository.GetAll(new GetAllUsersQuery());

            return users
                .Where(u => u.CreatedDate != DateTime.MinValue && u.CreatedDate >= query.StartDate && u.CreatedDate <= query.EndDate)
                .GroupBy(u => u.CreatedDate.Date)
                .Select(g => new UserCreationData
                {
                    Date = g.Key,
                    UserCount = g.Count()
                })
                .ToList();
        }
    }
}
