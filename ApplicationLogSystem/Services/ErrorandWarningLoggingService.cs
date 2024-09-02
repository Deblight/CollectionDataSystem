using ApplicationLogSystem.Command.LogofOwnSystem.CreateLog;
using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Services.Interface;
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

        static ErrorandWarningLoggingService()
        {
            try
            {
                ExceptionToStatusCodeMap = new Dictionary<Type, HttpStatusCode>
                {
                    { typeof(ArgumentException), HttpStatusCode.BadRequest }, // 400 - Warning
                    { typeof(UnauthorizedAccessException), HttpStatusCode.Unauthorized }, // 401 - Error
                    { typeof(InvalidOperationException), HttpStatusCode.Conflict }, // 409 - Error
                    { typeof(NotImplementedException), HttpStatusCode.NotImplemented }, // 501 - Error
                    { typeof(NullReferenceException), HttpStatusCode.InternalServerError }, // 500 - Error
                    { typeof(InvalidCastException), HttpStatusCode.BadRequest }, // 400 - Warning
                    { typeof(OutOfMemoryException), HttpStatusCode.ServiceUnavailable }, // 503 - Error
                    { typeof(StackOverflowException), HttpStatusCode.InternalServerError }, // 500 - Error
                    { typeof(TimeoutException), HttpStatusCode.RequestTimeout }, // 408 - Warning
                    { typeof(FormatException), HttpStatusCode.BadRequest }, // 400 - Warning
                    { typeof(IndexOutOfRangeException), HttpStatusCode.BadRequest }, // 400 - Warning
                    { typeof(IOException), HttpStatusCode.InternalServerError }, // 500 - Error
                    { typeof(NotSupportedException), HttpStatusCode.MethodNotAllowed }, // 405 - Warning
                    { typeof(DivideByZeroException), HttpStatusCode.InternalServerError }, // 500 - Error
                    { typeof(AccessViolationException), HttpStatusCode.Forbidden }, // 403 - Error
                    { typeof(DirectoryNotFoundException), HttpStatusCode.NotFound }, // 404 - Warning
                    { typeof(FileNotFoundException), HttpStatusCode.NotFound }, // 404 - Warning
                    { typeof(KeyNotFoundException), HttpStatusCode.NotFound }, // 404 - Warning
                    { typeof(OperationCanceledException), HttpStatusCode.RequestTimeout }, // 408 - Warning
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing ExceptionToStatusCodeMap: {ex.Message}");
                throw; // Re-throw to capture the exact exception causing the issue
            }
        }

        public ErrorandWarningLoggingService(ICreateLogHandler<CreateLogCommand, int> createLogHandler)
        {
            _createLogHandler = createLogHandler;
        }

        public async Task LogErrorAsync(Exception ex, string eventSource, double responseTime = 0)
        {
            // Get the HTTP status code from the dictionary or default to 0 for general exceptions
            int errorCode;
            string errorDescription;
            int category;

            if (ExceptionToStatusCodeMap.TryGetValue(ex.GetType(), out var statusCode))
            {
                errorCode = (int)statusCode;
                errorDescription = ex.Message;

                // Categorize as "Error" if it's a GET method error or a severe status
                if (eventSource.Contains("Get") || statusCode >= HttpStatusCode.InternalServerError)
                {
                    category = 3; // Error
                }
                else
                {
                    // Other cases, check if it's considered a warning based on status
                    category = statusCode == HttpStatusCode.BadRequest ||
                               statusCode == HttpStatusCode.RequestTimeout ||
                               statusCode == HttpStatusCode.NotFound
                               ? 2 : 3; // Warning = 2, Error = 3
                }
            }
            else
            {
                errorCode = 0;
                errorDescription = "Exception Error: " + ex.Message;
                category = 3; // Default to "Error" if not explicitly categorized
            }

            // Gather the full stack trace, including inner exceptions
            var fullStackTrace = ex.StackTrace;
            if (ex.InnerException != null)
            {
                fullStackTrace += "\nInner Exception StackTrace: " + ex.InnerException.StackTrace;
            }

            // Create the log command with the full stack trace and response time
            var command = new CreateLogCommand(
                title: eventSource.Contains("User") ? "User Error" : "System Error",
                description: errorDescription, // Use the custom error description
                createdDate: DateTime.UtcNow,
                eventSource: eventSource,
                errorCode: errorCode, // Use the HTTP status code or 0 for general exceptions
                stackTrace: fullStackTrace, // Log full stack trace including inner exceptions
                category: category, // Using int for category (1 = Event, 2 = Warning, 3 = Error)
                responseTime: responseTime // Include response time
            );

            await _createLogHandler.HandleAsync(command);
        }
    }
}
