using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Command.ChartConfigurations.Interface;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using ApplicationLogSystem.Queries.ChartConfigurations.Interface;

namespace ApplicationLogSystem.Queries.ChartConfigurations.GetAllChartConfiguration
{
    public class GetAllChartConfigurationsCommandHandler : IGetAllChartConfigurationsHandler
    {
        private readonly IChartConfigurationRepository _repository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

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
            var stopwatch = Stopwatch.StartNew();
            try
            {
                // Fetch all chart configurations for the user
                var chartConfigurations = await _repository.GetByUserIdAsync(command.UserId);

                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                await _eventLoggingService.LogEventAsync(
                    title: "Retrieved All Chart Configurations",
                    description: $"Successfully retrieved chart configurations for user with ID {command.UserId}.",
                    eventSource: "GetAllChartConfigurationsCommandHandler",
                    successStatusKey: "OK",
                    category: Log.LogCategory.Event,
                    responseTime: responseTime
                );

                return chartConfigurations;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                await _errorLoggingService.LogErrorAsync(
                    ex,
                    "GetAllChartConfigurationsCommandHandler",
                    stopwatch.Elapsed.TotalMilliseconds
                );
                throw;
            }
        }
    }
}
