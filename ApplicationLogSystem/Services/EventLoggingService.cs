using ApplicationLogSystem.Command.LogofOwnSystem.CreateLog;
using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models; // Add this to use LogCategory
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services
{
    public class EventLoggingService : IEventLoggingService
    {
        private readonly ICreateLogHandler<CreateLogCommand, int> _createLogHandler;
        private static readonly Dictionary<string, HttpStatusCode> SuccessStatusCodeMap;

        private static readonly TimeZoneInfo danishTimeZone;

        // Static constructor to initialize static members
        static EventLoggingService()
        {
            try
            {
                // Initialize time zone to Danish time
                danishTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");

                // Initialize the success status code map
                SuccessStatusCodeMap = new Dictionary<string, HttpStatusCode>
                {
                    { "Created", HttpStatusCode.Created }, // 201
                    { "OK", HttpStatusCode.OK }, // 200
                    { "Accepted", HttpStatusCode.Accepted }, // 202
                    { "NoContent", HttpStatusCode.NoContent }, // 204
                };
            }
            catch (TimeZoneNotFoundException)
            {
                Console.WriteLine("The Danish time zone 'Europe/Copenhagen' was not found. Using UTC as a fallback.");
                danishTimeZone = TimeZoneInfo.Utc;
            }
            catch (InvalidTimeZoneException)
            {
                Console.WriteLine("The Danish time zone 'Europe/Copenhagen' is invalid. Using UTC as a fallback.");
                danishTimeZone = TimeZoneInfo.Utc;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing EventLoggingService: {ex.Message}");
                throw;
            }
        }

        public EventLoggingService(ICreateLogHandler<CreateLogCommand, int> createLogHandler)
        {
            _createLogHandler = createLogHandler;
        }

        public async Task LogEventAsync(string title, string description, string eventSource, string successStatusKey, Log.LogCategory category, string stackTrace = null, double responseTime = 0)
        {
            try
            {
                // Retrieve the appropriate status code or use OK as a default
                int successCode = (int)(SuccessStatusCodeMap.ContainsKey(successStatusKey) ? SuccessStatusCodeMap[successStatusKey] : HttpStatusCode.OK);

                var command = new CreateLogCommand(
                    title: title,
                    description: description,
                    createdDate: TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, danishTimeZone), // Convert to Danish time
                    eventSource: eventSource,
                    errorCode: successCode,
                    stackTrace: stackTrace ?? "Completed Event",
                     category: category, // Pass LogCategory enum directly
                    responseTime: responseTime
                );

                // Handle the log command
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
