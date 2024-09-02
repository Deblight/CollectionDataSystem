using ApplicationLogSystem.Command.LogofOwnSystem.CreateLog;
using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Services.Interface;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services
{
    public class EventLoggingService : IEventLoggingService
    {
        private readonly ICreateLogHandler<CreateLogCommand, int> _createLogHandler;

        private static readonly Dictionary<string, HttpStatusCode> SuccessStatusCodeMap = new Dictionary<string, HttpStatusCode>
        {
            { "Created", HttpStatusCode.Created }, // 201
            { "OK", HttpStatusCode.OK }, // 200
            { "Accepted", HttpStatusCode.Accepted }, // 202
            { "NoContent", HttpStatusCode.NoContent }, // 204
        };

        public EventLoggingService(ICreateLogHandler<CreateLogCommand, int> createLogHandler)
        {
            _createLogHandler = createLogHandler;
        }

        public async Task LogEventAsync(string title, string description, string eventSource, string successStatusKey, int category, string stackTrace = null, double responseTime = 0)
        {
            try
            {
                int successCode = (int)(SuccessStatusCodeMap.ContainsKey(successStatusKey) ? SuccessStatusCodeMap[successStatusKey] : HttpStatusCode.OK);

                var command = new CreateLogCommand(
                    title: title,
                    description: description,
                    createdDate: DateTime.UtcNow,
                    eventSource: eventSource,
                    errorCode: successCode,
                    stackTrace: stackTrace ?? "Completed Event",
                    category: category,
                    responseTime: responseTime // Inkluder ResponseTime
                );

                await _createLogHandler.HandleAsync(command);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error logging event: {ex.Message}");
                throw;
            }
        }
    }
}
