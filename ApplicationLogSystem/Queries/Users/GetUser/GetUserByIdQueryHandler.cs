using DomainLogSystem.Models;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Queries.Users.Interface;
using ApplicationLogSystem.Services.Interface;
using System;
using System.Diagnostics;

namespace ApplicationLogSystem.Queries.Users.GetUser
{
    public class GetUserByIdQueryHandler : IGetUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        public GetUserByIdQueryHandler(
            IUserRepository userRepository,
            IErrorandWarningLoggingService errorLoggingService,
            IEventLoggingService eventLoggingService)
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public User Handle(GetUserByIdQuery query)
        {
            // Start tidstagningen for at måle responstiden
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var user = _userRepository.GetById(query.UserId);

                // Stop tidstagningen og beregn responstiden
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                // Kontrollér om brugeren blev fundet
                if (user == null)
                {
                    throw new ArgumentException($"User with ID {query.UserId} does not exist.");
                }

                // Log den succesfulde hentning som en event
                _eventLoggingService.LogEventAsync(
                    title: "Get User",
                    description: $"User {user.Username} (ID: {user.UserId}) was successfully retrieved.",
                    eventSource: "GetUserByIdQueryHandler",
                    successStatusKey: "OK",
                    category: Log.LogCategory.Event,
                    stackTrace: null,
                    responseTime: responseTime
                ).Wait();

                return user;
            }
            catch (ArgumentException ex)
            {
                // Stop tidstagningen i tilfælde af en fejl
                stopwatch.Stop();

                // Log fejlen specifikt for argumentfejl og kast den videre
                _errorLoggingService.LogErrorAsync(ex, "GetUserByIdQueryHandler", stopwatch.Elapsed.TotalMilliseconds).Wait();
                throw;
            }
            catch (Exception ex)
            {
                // Stop tidstagningen i tilfælde af en fejl
                stopwatch.Stop();

                // Log andre fejl og kast dem videre
                _errorLoggingService.LogErrorAsync(ex, "GetUserByIdQueryHandler", stopwatch.Elapsed.TotalMilliseconds).Wait();
                throw;
            }
        }
    }
}
