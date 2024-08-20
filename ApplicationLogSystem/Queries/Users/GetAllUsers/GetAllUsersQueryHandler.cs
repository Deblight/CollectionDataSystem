using ApplicationLogSystem.Queries.Users.Interface;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;

namespace ApplicationLogSystem.Queries.Users.GetAllUsers
{
    public class GetAllUsersQueryHandler : IGetAllUsersHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorLoggingService _errorLoggingService;

        public GetAllUsersQueryHandler(IUserRepository userRepository, IErrorLoggingService errorLoggingService)
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
        }

        public IEnumerable<User> Handle(GetAllUsersQuery query)
        {
            try
            {
                return _userRepository.GetAll(query);
            }
            catch (Exception ex)
            {
                _errorLoggingService.LogErrorAsync(ex, "GetAllUsersQueryHandler").Wait();
                throw;
            }
        }
    }
}
