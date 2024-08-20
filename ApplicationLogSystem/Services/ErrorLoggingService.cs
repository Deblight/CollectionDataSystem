using ApplicationLogSystem.Command.LogofOwnSystem.CreateLog;
using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Services.Interface;
using System;
using System.Collections.Generic;
using System.Net; // For HttpStatusCode
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services
{
    public class ErrorLoggingService : IErrorLoggingService
    {
        private readonly ICreateLogHandler<CreateLogCommand, int> _createLogHandler;

        // Initialize the ExceptionToStatusCodeMap in a static constructor
        private static readonly Dictionary<Type, HttpStatusCode> ExceptionToStatusCodeMap;

        static ErrorLoggingService()
        {
            try
            {
                ExceptionToStatusCodeMap = new Dictionary<Type, HttpStatusCode>
                {
                    { typeof(ArgumentException), HttpStatusCode.BadRequest }, // 400
                    { typeof(UnauthorizedAccessException), HttpStatusCode.Unauthorized }, // 401
                    { typeof(InvalidOperationException), HttpStatusCode.Conflict }, // 409
                    { typeof(NotImplementedException), HttpStatusCode.NotImplemented }, // 501
                    { typeof(NullReferenceException), HttpStatusCode.InternalServerError }, // 500
                    { typeof(InvalidCastException), HttpStatusCode.BadRequest }, // 400
                    { typeof(OutOfMemoryException), HttpStatusCode.ServiceUnavailable }, // 503
                    { typeof(StackOverflowException), HttpStatusCode.InternalServerError }, // 500
                    { typeof(TimeoutException), HttpStatusCode.RequestTimeout }, // 408
                    { typeof(FormatException), HttpStatusCode.BadRequest }, // 400
                    { typeof(IndexOutOfRangeException), HttpStatusCode.BadRequest }, // 400
                    { typeof(IOException), HttpStatusCode.InternalServerError }, // 500
                    { typeof(NotSupportedException), HttpStatusCode.MethodNotAllowed }, // 405
                    { typeof(DivideByZeroException), HttpStatusCode.InternalServerError }, // 500
                    { typeof(AccessViolationException), HttpStatusCode.Forbidden }, // 403
                    { typeof(DirectoryNotFoundException), HttpStatusCode.NotFound }, // 404
                    { typeof(FileNotFoundException), HttpStatusCode.NotFound }, // 404
                    { typeof(KeyNotFoundException), HttpStatusCode.NotFound }, // 404
                    { typeof(OperationCanceledException), HttpStatusCode.RequestTimeout }, // 408
                   
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing ExceptionToStatusCodeMap: {ex.Message}");
                throw; // Re-throw to capture the exact exception causing the issue
            }   
        }

        public ErrorLoggingService(ICreateLogHandler<CreateLogCommand, int> createLogHandler)
        {
            _createLogHandler = createLogHandler;
        }

        public async Task LogErrorAsync(Exception ex, string eventSource)
        {
            // Get the HTTP status code from the dictionary or default to 500
            var errorCode = (int)(ExceptionToStatusCodeMap.TryGetValue(ex.GetType(), out var statusCode)
                ? statusCode
                : HttpStatusCode.InternalServerError);

            var command = new CreateLogCommand(
                title: eventSource.Contains("User") ? "User Error" : "System Error",
                description: ex.Message,
                createdDate: DateTime.UtcNow,
                eventSource: eventSource,
                type: errorCode // Use the HTTP status code as the type
            );

            await _createLogHandler.HandleAsync(command);
        }

    }
}
