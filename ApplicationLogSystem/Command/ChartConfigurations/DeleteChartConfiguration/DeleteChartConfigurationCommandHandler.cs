using ApplicationLogSystem.Command.ChartConfigurations.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface; // Add this for logging services
using DomainLogSystem.Models;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.ChartConfigurations.DeleteChartConfiguration
{
    public class DeleteChartConfigurationCommandHandler : IDeleteChartConfigurationHandler
    {
        private readonly IChartConfigurationRepository _repository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        // Constructor to inject dependencies
        public DeleteChartConfigurationCommandHandler(
            IChartConfigurationRepository repository,
            IErrorandWarningLoggingService errorLoggingService,
            IEventLoggingService eventLoggingService)
        {
            _repository = repository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public async Task<bool> Handle(DeleteChartConfigurationCommand command)
        {
            // Start the stopwatch to measure response time
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var chartConfig = await _repository.GetByIdAsync(command.ChartConfigurationId);
                if (chartConfig == null)
                {
                    // Log the failed delete attempt
                    stopwatch.Stop();
                    await _errorLoggingService.LogErrorAsync(
                        new ArgumentException($"Chart configuration with ID {command.ChartConfigurationId} not found."),
                        "DeleteChartConfigurationCommandHandler",
                        stopwatch.Elapsed.TotalMilliseconds
                    );

                    return false;
                }

                await _repository.DeleteAsync(chartConfig);

                // Stop the stopwatch and get the response time
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                // Log successful chart deletion event
                await _eventLoggingService.LogEventAsync(
                    title: "Chart Configuration Deleted",
                    description: $"Chart configuration with ID {command.ChartConfigurationId} was successfully deleted.",
                    eventSource: "DeleteChartConfigurationCommandHandler",
                    successStatusKey: "NoContent",
                    category: Log.LogCategory.Event, // Event category
                    responseTime: responseTime
                );

                return true;
            }
            catch (Exception ex)
            {
                stopwatch.Stop(); // Stop the stopwatch if an error occurs

                // Log the error with response time
                await _errorLoggingService.LogErrorAsync(ex, "DeleteChartConfigurationCommandHandler", stopwatch.Elapsed.TotalMilliseconds);
                throw;
            }
        }
    }
}
