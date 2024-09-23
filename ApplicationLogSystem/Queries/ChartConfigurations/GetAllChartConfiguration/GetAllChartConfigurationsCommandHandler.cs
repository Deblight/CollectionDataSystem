using ApplicationLogSystem.IRepository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using DomainLogSystem.Models;
using ApplicationLogSystem.Queries.ChartConfigurations.Interface;
using ApplicationLogSystem.Services.Interface; // Add this for logging services

namespace ApplicationLogSystem.Queries.ChartConfigurations.GetAllChartConfiguration
{
    public class GetAllChartConfigurationsCommandHandler : IGetAllChartConfigurationsHandler
    {
        private readonly IChartConfigurationRepository _repository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

        // Constructor to inject the necessary services
        public GetAllChartConfigurationsCommandHandler(
            IChartConfigurationRepository repository,
            IErrorandWarningLoggingService errorLoggingService,
            IEventLoggingService eventLoggingService)
        {
            _repository = repository;
            _errorLoggingService = errorLoggingService;
            _eventLoggingService = eventLoggingService;
        }

        public async Task<List<ChartConfiguration>> Handle(GetAllChartConfigurationsCommand command)
        {
            // Start stopwatch to measure the response time
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Fetch all chart configurations for the user
                var chartConfigurations = await _repository.GetByUserIdAsync(command.UserId);

                // Stop the stopwatch and calculate the response time
                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                // Log successful retrieval of chart configurations
                await _eventLoggingService.LogEventAsync(
                    title: "Retrieved All Chart Configurations",
                    description: $"Successfully retrieved chart configurations for user with ID {command.UserId}.",
                    eventSource: "GetAllChartConfigurationsCommandHandler",
                    successStatusKey: "OK",
                    category: Log.LogCategory.Event, // Event category
                    responseTime: responseTime
                );

                return chartConfigurations;
            }
            catch (Exception ex)
            {
                stopwatch.Stop(); // Stop the stopwatch in case of error

                // Log the error with the response time
                await _errorLoggingService.LogErrorAsync(ex, "GetAllChartConfigurationsCommandHandler", stopwatch.Elapsed.TotalMilliseconds);
                throw;
            }
        }
    }
}
