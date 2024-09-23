using ApplicationLogSystem.Queries.Users.Interface;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
using System.Diagnostics;

namespace ApplicationLogSystem.Queries.Users.GetAllUsers
{
    public class GetAllUsersQueryHandler : IGetAllUsersHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        public GetAllUsersQueryHandler(
            IUserRepository userRepository,
            IErrorandWarningLoggingService errorLoggingService,
            IEventLoggingService eventLoggingService)
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public IEnumerable<User> Handle(GetAllUsersQuery query)
        {
            // Start tidstagningen for at måle responstiden
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var users = _userRepository.GetAll(query);

                // Stop tidstagningen og beregn responstiden
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                // Log den succesfulde hentning af alle brugere som en event
                _eventLoggingService.LogEventAsync(
                    title: "Get All Users",
                    description: $"All users were successfully retrieved. Count: {users?.Count() ?? 0}",
                    eventSource: "GetAllUsersQueryHandler",
                    successStatusKey: "OK",
                   category: Log.LogCategory.Event,
                    stackTrace: null,
                    responseTime: responseTime
                ).Wait();

                return users;
            }
            catch (Exception ex)
            {
                // Stop tidstagningen i tilfælde af en fejl
                stopwatch.Stop();

                _errorLoggingService.LogErrorAsync(ex, "GetAllUsersQueryHandler", stopwatch.Elapsed.TotalMilliseconds).Wait();
                throw;
            }
        }
    }
}
