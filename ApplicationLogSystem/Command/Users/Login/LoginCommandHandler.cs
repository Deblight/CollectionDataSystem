using ApplicationLogSystem.Command.Users.Interface;
using ApplicationLogSystem.IRepository;
using DomainLogSystem.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApplicationLogSystem.Services.Interface;
using Microsoft.Extensions.Options;
using System;
using System.Diagnostics; // For Stopwatch

namespace ApplicationLogSystem.Command.Users.Login
{
    public class LoginCommandHandler : ILoginHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtSettings _jwtSettings;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        public LoginCommandHandler(IUserRepository userRepository, IOptions<JwtSettings> jwtSettings, IErrorandWarningLoggingService errorLoggingService, IEventLoggingService eventLoggingService)
        {
            _userRepository = userRepository;
            _jwtSettings = jwtSettings.Value;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public string Handle(LoginCommand command)
        {
            // Start tidstagningen for at måle responstiden
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var user = _userRepository.GetByEmail(command.Email);
                if (user == null)
                {
                    throw new ArgumentException("Invalid email or password: User not found.");
                }

                if (!VerifyPasswordHash(command.Password, user.PasswordHash, user.PasswordSalt))
                {
                    throw new ArgumentException("Invalid email or password: Incorrect password.");
                }

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim(ClaimTypes.Email, user.Email)
                    }),
                    Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiresInMinutes),
                    Issuer = _jwtSettings.Issuer,
                    Audience = _jwtSettings.Audience,
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);

                // Stop tidstagningen og beregn responstiden
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                // Log the successful login event with response time
                _eventLoggingService.LogEventAsync(
                    title: "User Login",
                    description: $"User {user.Username} logged in successfully.",
                    eventSource: "LoginCommandHandler",
                    successStatusKey: "OK",
                     category: Log.LogCategory.Event, // Event category
                    stackTrace: null,
                    responseTime: responseTime
                ).Wait();

                return tokenHandler.WriteToken(token);
            }
            catch (Exception ex)
            {
                stopwatch.Stop(); // Stop tidstagningen, hvis der opstår en fejl

                // Log the exact error message and stack trace
                _errorLoggingService.LogErrorAsync(ex, $"LoginCommandHandler: {ex.Message}", stopwatch.Elapsed.TotalMilliseconds).Wait();
                throw new ApplicationException($"An error occurred while processing the login: {ex.Message}");
            }
        }

        private bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            using (var hmac = new System.Security.Cryptography.HMACSHA512(storedSalt))
            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != storedHash[i]) return false;
                }
            }
            return true;
        }
    }
}
