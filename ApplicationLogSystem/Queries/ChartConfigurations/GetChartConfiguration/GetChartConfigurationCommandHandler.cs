using ApplicationLogSystem.IRepository;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using DomainLogSystem.Models;
using ApplicationLogSystem.Queries.ChartConfigurations.Interface;
using ApplicationLogSystem.Services.Interface; // For logging services

namespace ApplicationLogSystem.Queries.ChartConfigurations.GetChartConfiguration
{
    public class GetChartConfigurationCommandHandler : IGetChartConfigurationHandler
    {
        private readonly IChartConfigurationRepository _repository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        // Constructor to inject the necessary services
        public GetChartConfigurationCommandHandler(
            IChartConfigurationRepository repository,
            IErrorandWarningLoggingService errorLoggingService,
            IEventLoggingService eventLoggingService)
        {
            _repository = repository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public async Task<ChartConfiguration> Handle(GetChartConfigurationCommand command)
        {
            // Start stopwatch to measure response time
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Retrieve the chart configuration by ID
                var chartConfig = await _repository.GetByIdAsync(command.ChartConfigurationId);

                if (chartConfig == null)
                {
                    // Log the case when the configuration is not found
                    await _errorLoggingService.LogErrorAsync(
                        new KeyNotFoundException($"Chart configuration with ID {command.ChartConfigurationId} not found."),
                        "GetChartConfigurationCommandHandler"
                    );
                    return null;
                }

                // Stop the stopwatch and calculate the response time
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                // Log successful retrieval of the chart configuration
                await _eventLoggingService.LogEventAsync(
                    title: "Retrieved Chart Configuration",
                    description: $"Successfully retrieved chart configuration with ID {command.ChartConfigurationId}.",
                    eventSource: "GetChartConfigurationCommandHandler",
                    successStatusKey: "OK",
                    category: Log.LogCategory.Event, // Event category
                    responseTime: responseTime
                );

                return chartConfig;
            }
            catch (Exception ex)
            {
                stopwatch.Stop(); // Stop the stopwatch in case of an error

                // Log the error with the response time
                await _errorLoggingService.LogErrorAsync(ex, "GetChartConfigurationCommandHandler", stopwatch.Elapsed.TotalMilliseconds);
                throw;
            }
        }
    }
}
