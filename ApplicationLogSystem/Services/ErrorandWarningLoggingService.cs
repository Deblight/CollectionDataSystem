using ApplicationLogSystem.Command.LogofOwnSystem.CreateLog;
using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models; // Include LogCategory from Log class
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services
{
    public class ErrorandWarningLoggingService : IErrorandWarningLoggingService
    {
        private readonly ICreateLogHandler<CreateLogCommand, int> _createLogHandler;

        // Initialize the ExceptionToStatusCodeMap in a static constructor
        private static readonly Dictionary<Type, HttpStatusCode> ExceptionToStatusCodeMap;
        private static readonly TimeZoneInfo danishTimeZone;

        static ErrorandWarningLoggingService()
        {
            try
            {
                // Find the Danish time zone
                danishTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");

                // Initialize the exception map
                ExceptionToStatusCodeMap = new Dictionary<Type, HttpStatusCode>
                {
                    { typeof(ArgumentException), HttpStatusCode.BadRequest },
                    { typeof(UnauthorizedAccessException), HttpStatusCode.Unauthorized },
                    { typeof(InvalidOperationException), HttpStatusCode.Conflict },
                    { typeof(NotImplementedException), HttpStatusCode.NotImplemented },
                    { typeof(NullReferenceException), HttpStatusCode.InternalServerError },
                    { typeof(InvalidCastException), HttpStatusCode.BadRequest },
                    { typeof(OutOfMemoryException), HttpStatusCode.ServiceUnavailable },
                    { typeof(StackOverflowException), HttpStatusCode.InternalServerError },
                    { typeof(TimeoutException), HttpStatusCode.RequestTimeout },
                    { typeof(FormatException), HttpStatusCode.BadRequest },
                    { typeof(IndexOutOfRangeException), HttpStatusCode.BadRequest },
                    { typeof(IOException), HttpStatusCode.InternalServerError },
                    { typeof(NotSupportedException), HttpStatusCode.MethodNotAllowed },
                    { typeof(DivideByZeroException), HttpStatusCode.InternalServerError },
                    { typeof(AccessViolationException), HttpStatusCode.Forbidden },
                    { typeof(DirectoryNotFoundException), HttpStatusCode.NotFound },
                    { typeof(FileNotFoundException), HttpStatusCode.NotFound },
                    { typeof(KeyNotFoundException), HttpStatusCode.NotFound },
                    { typeof(OperationCanceledException), HttpStatusCode.RequestTimeout },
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
                Console.WriteLine($"Error initializing service: {ex.Message}");
                throw;
            }
        }

        public ErrorandWarningLoggingService(ICreateLogHandler<CreateLogCommand, int> createLogHandler)
        {
            _createLogHandler = createLogHandler;
        }

        public async Task LogErrorAsync(Exception ex, string eventSource, double responseTime = 0)
        {
            int errorCode;
            string errorDescription;
            Log.LogCategory category;

            if (ExceptionToStatusCodeMap.TryGetValue(ex.GetType(), out var statusCode))
            {
                errorCode = (int)statusCode;
                errorDescription = ex.Message;

                if (eventSource.Contains("Get") || statusCode >= HttpStatusCode.InternalServerError)
                {
                    category = Log.LogCategory.Error;
                }
                else
                {
                    category = (statusCode == HttpStatusCode.BadRequest || statusCode == HttpStatusCode.RequestTimeout || statusCode == HttpStatusCode.NotFound)
                        ? Log.LogCategory.Warning
                        : Log.LogCategory.Error;
                }
            }
            else
            {
                errorCode = 0;
                errorDescription = "Exception Error: " + ex.Message;
                category = Log.LogCategory.Error; // Default to "Error"
            }

            // Gather the full stack trace, including inner exceptions
            var fullStackTrace = ex.StackTrace;
            if (ex.InnerException != null)
            {
                fullStackTrace += "\nInner Exception StackTrace: " + ex.InnerException.StackTrace;
            }

            // Use Danish time zone or UTC fallback for log creation date
            var command = new CreateLogCommand(
                title: eventSource.Contains("User") ? "User Error" : "System Error",
                description: errorDescription,
                createdDate: TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, danishTimeZone),
                eventSource: eventSource,
                errorCode: errorCode,
                stackTrace: fullStackTrace,
                category: category,
                responseTime: responseTime
            );


            await _createLogHandler.HandleAsync(command);
        }
    }
}
