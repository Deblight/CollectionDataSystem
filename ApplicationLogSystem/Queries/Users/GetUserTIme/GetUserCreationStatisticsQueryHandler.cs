using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Queries.Users.GetAllUsers;
using ApplicationLogSystem.Queries.Users.GetUserTIme;
using ApplicationLogSystem.Queries.Users.Interface;
using ApplicationLogSystem.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ApplicationLogSystem.Queries.Users.GetUserTIme
{
    public class GetUserCreationStatisticsQueryHandler : IGetUserCreationStatisticsHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;

        public GetUserCreationStatisticsQueryHandler(IUserRepository userRepository, IErrorandWarningLoggingService errorLoggingService)
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
        }

        public List<UserCreationData> Handle(GetUserCreationStatisticsQuery query)
        {
            try
            {
                // Validering af datoer
                if (query.StartDate > query.EndDate)
                {
                    throw new ArgumentException("StartDate cannot be greater than EndDate.");
                }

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
            catch (ArgumentException ex)
            {
                // Specifik fejlhåndtering for logiske fejl
                _errorLoggingService.LogErrorAsync(ex, "GetUserCreationStatisticsQueryHandler - ArgumentException").Wait();
                throw;
            }
            catch (Exception ex)
            {
                // Generel fejlhåndtering for alle andre fejl
                _errorLoggingService.LogErrorAsync(ex, "GetUserCreationStatisticsQueryHandler").Wait();
                throw;
            }
        }
    }
}
