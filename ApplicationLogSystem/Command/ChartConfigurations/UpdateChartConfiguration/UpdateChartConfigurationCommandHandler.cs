using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Command.ChartConfigurations.Interface;
using ApplicationLogSystem.Services.Interface; // Add this for logging services
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using DomainLogSystem.Models;

namespace ApplicationLogSystem.Command.ChartConfigurations.UpdateChartConfiguration
{
    public class UpdateChartConfigurationCommandHandler : IUpdateChartConfigurationHandler
    {
        private readonly IChartConfigurationRepository _repository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        // Constructor to inject dependencies
        public UpdateChartConfigurationCommandHandler(
            IChartConfigurationRepository repository,
            IErrorandWarningLoggingService errorLoggingService,
            IEventLoggingService eventLoggingService)
        {
            _repository = repository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public async Task<bool> Handle(UpdateChartConfigurationCommand command)
        {
            // Start the stopwatch to measure response time
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var chartConfig = await _repository.GetByIdAsync(command.ChartConfigurationId);
                if (chartConfig == null)
                {
                    // Log the failed update attempt
                    stopwatch.Stop();
                    await _errorLoggingService.LogErrorAsync(
                        new ArgumentException($"Chart configuration with ID {command.ChartConfigurationId} not found."),
                        "UpdateChartConfigurationCommandHandler",
                        stopwatch.Elapsed.TotalMilliseconds
                    );

                    return false;
                }

                // Update the chart configuration fields
                chartConfig.Title = command.Title;
                chartConfig.ChartType = command.ChartType;
                chartConfig.Mode = command.Mode;

                await _repository.UpdateAsync(chartConfig);

                // Stop the stopwatch and get the response time
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                // Log successful update event
                await _eventLoggingService.LogEventAsync(
                    title: "Chart Configuration Updated",
                    description: $"Chart configuration with ID {command.ChartConfigurationId} was successfully updated.",
                    eventSource: "UpdateChartConfigurationCommandHandler",
                    successStatusKey: "OK",
                    category: Log.LogCategory.Event, // Event category
                    responseTime: responseTime
                );

                return true;
            }
            catch (Exception ex)
            {
                stopwatch.Stop(); // Stop the stopwatch if an error occurs

                // Log the error with response time
                await _errorLoggingService.LogErrorAsync(ex, "UpdateChartConfigurationCommandHandler", stopwatch.Elapsed.TotalMilliseconds);
                throw;
            }
        }
    }
}
