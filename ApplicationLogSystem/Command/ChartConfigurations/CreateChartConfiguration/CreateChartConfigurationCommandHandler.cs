using ApplicationLogSystem.Command.ChartConfigurations.Interface;
using ApplicationLogSystem.IRepository;
using DomainLogSystem.Models; // Make sure this is the correct namespace for the ChartConfiguration class
using ApplicationLogSystem.Services.Interface; // Add this to use logging services
using System.Diagnostics;

namespace ApplicationLogSystem.Command.ChartConfigurations.CreateChartConfiguration
{
    public class CreateChartConfigurationCommandHandler : ICreateChartConfigurationHandler
    {
        private readonly IChartConfigurationRepository _repository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        // Constructor to inject dependencies
        public CreateChartConfigurationCommandHandler(
            IChartConfigurationRepository repository,
            IErrorandWarningLoggingService errorLoggingService,
            IEventLoggingService eventLoggingService)
        {
            _repository = repository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public async Task<int> Handle(CreateChartConfigurationCommand command)
        {
            // Start the stopwatch to measure response time
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var chartConfig = new ChartConfiguration  // Fully qualify the class
                {
                    ChartConfigurationId = command.ChartConfigurationId,
                    ChartType = command.ChartType,
                    Title = command.Title,
                    Interval = command.Interval,
                    Size = command.Size,
                    UserId = command.UserId,
                    Api = command.Api,
                    Type = command.Type,

                };

                await _repository.AddAsync(chartConfig);

                // Stop the stopwatch and get the response time
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                // Log successful chart creation event
                await _eventLoggingService.LogEventAsync(
                    title: "Chart Configuration Created",
                    description: $"Chart configuration '{command.Title}' was successfully created.",
                    eventSource: "CreateChartConfigurationCommandHandler",
                    successStatusKey: "Created",
                    category: Log.LogCategory.Event, // Use the enum instead of int
                    responseTime: responseTime
                );


                return chartConfig.ChartConfigurationId;
            }
            catch (Exception ex)
            {
                stopwatch.Stop(); // Stop the stopwatch if an error occurs

                // Log the error with response time
                await _errorLoggingService.LogErrorAsync(ex, "CreateChartConfigurationCommandHandler", stopwatch.Elapsed.TotalMilliseconds);
                throw;
            }
        }
    }
}
