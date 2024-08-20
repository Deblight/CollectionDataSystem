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
        private readonly IErrorLoggingService _errorLoggingService;

        public GetUserByIdQueryHandler(IUserRepository userRepository, IErrorLoggingService errorLoggingService)
        {
            _userRepository = userRepository;
            _errorLoggingService = errorLoggingService;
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
