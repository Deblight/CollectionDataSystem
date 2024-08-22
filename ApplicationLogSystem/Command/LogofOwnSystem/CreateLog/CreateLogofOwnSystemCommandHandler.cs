using DomainLogSystem.Models;
using System.Threading.Tasks;
using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services;
using System;

namespace ApplicationLogSystem.Command.LogofOwnSystem.CreateLog
{
    public class CreateLogCommandHandler : ICreateLogHandler<CreateLogCommand, int>
    {
        private readonly ILogRepository _logRepository;
        private readonly INotificationService _notificationService;

        public CreateLogCommandHandler(ILogRepository logRepository, INotificationService notificationService)
        {
            _logRepository = logRepository;
            _notificationService = notificationService;
        }

        public async Task<int> HandleAsync(CreateLogCommand command)
        {
            try
            {
                var log = new Log
                {
                    Title = command.Title,
                    Description = command.Description,
                    CreatedDate = command.CreatedDate,
                    EventSource = command.EventSource,
                    Type = command.Type,
                    Category = command.Category,
                    StackTrace = command.StackTrace 

                };

                var result = await _logRepository.AddAsync(log);

                try
                {
                    // Notify clients of the new log entry
                    await _notificationService.NotifyLogCreatedAsync(log);
                }
                catch (Exception notifyEx)
                {
                    // Hvis der opstår en fejl under notifikationen, logges den til en fallback-metode eller systemlog
                    // Her kan du bruge en anden logmekanisme, fx en simpel tekstfil eller en systemlog
                    Console.WriteLine($"Error notifying clients: {notifyEx.Message}");
                }

                return result;
            }
            catch (Exception ex)
            {
                // Hvis der opstår en fejl under selve logningsprocessen, kan den logges et andet sted eller behandles
                Console.WriteLine($"Error handling log command: {ex.Message}");
                throw;
            }
        }
    }
}
