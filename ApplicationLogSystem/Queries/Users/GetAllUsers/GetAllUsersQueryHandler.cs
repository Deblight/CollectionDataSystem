using ApplicationLogSystem.Queries.Users.Interface;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using ApplicationLogSystem.Services;

namespace ApplicationLogSystem.Queries.Users.GetAllUsers
{
    public class GetAllUsersQueryHandler : IGetAllUsersHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService; // Tilføjet IEventLoggingService

        public GetAllUsersQueryHandler(
            IUserRepository userRepository,
            IErrorandWarningLoggingService errorLoggingService,
            IEventLoggingService eventLoggingService) // Modtaget IEventLoggingService i constructoren
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public IEnumerable<User> Handle(GetAllUsersQuery query)
        {
            try
            {
                var users = _userRepository.GetAll(query);

                // Log den succesfulde hentning af alle brugere som en event
                _eventLoggingService.LogEventAsync(
                    title: "Get All Users",
                    description: $"All users were successfully retrieved. Count: {users?.Count() ?? 0}",
                    eventSource: "GetAllUsersQueryHandler",
                    successStatusKey: "OK",
                    category: "Event"
                ).Wait();

                return users;
            }
            catch (Exception ex)
            {
                _errorLoggingService.LogErrorAsync(ex, "GetAllUsersQueryHandler").Wait();
                throw;
            }
        }
    }
}
