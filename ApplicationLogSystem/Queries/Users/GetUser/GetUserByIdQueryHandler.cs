using DomainLogSystem.Models;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Queries.Users.Interface;
using ApplicationLogSystem.Services.Interface;
using System;

namespace ApplicationLogSystem.Queries.Users.GetUser
{
    public class GetUserByIdQueryHandler : IGetUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService; // Tilføjet IEventLoggingService

        public GetUserByIdQueryHandler(
            IUserRepository userRepository,
            IErrorandWarningLoggingService errorLoggingService,
            IEventLoggingService eventLoggingService) // Modtaget IEventLoggingService i constructoren
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public User Handle(GetUserByIdQuery query)
        {
            try
            {
                var user = _userRepository.GetById(query.UserId);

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
                    category: "Event"
                ).Wait();

                return user;
            }
            catch (ArgumentException ex)
            {
                // Log fejlen specifikt for argumentfejl og kast den videre
                _errorLoggingService.LogErrorAsync(ex, "GetUserByIdQueryHandler").Wait();
                throw;
            }
            catch (Exception ex)
            {
                // Log andre fejl og kast dem videre
                _errorLoggingService.LogErrorAsync(ex, "GetUserByIdQueryHandler").Wait();
                throw;
            }
        }
    }
}
