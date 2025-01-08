using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Queries.ChartConfigurations.Interface;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.ChartConfigurations.GetChartConfiguration
{
    public class GetChartConfigurationCommandHandler : IGetChartConfigurationHandler
    {
        private readonly IChartConfigurationRepository _repository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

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
            var stopwatch = Stopwatch.StartNew();
            try
            {
                var chartConfig = await _repository.GetByIdAsync(command.ChartConfigurationId);

                if (chartConfig == null)
                {
                    await _errorLoggingService.LogErrorAsync(
                        new KeyNotFoundException($"Chart configuration with ID {command.ChartConfigurationId} not found."),
                        "GetChartConfigurationCommandHandler"
                    );
                    return null;
                }

                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                await _eventLoggingService.LogEventAsync(
                    title: "Retrieved Chart Configuration",
                    description: $"Successfully retrieved chart configuration with ID {command.ChartConfigurationId}.",
                    eventSource: "GetChartConfigurationCommandHandler",
                    successStatusKey: "OK",
                    category: Log.LogCategory.Event,
                    responseTime: responseTime
                );

                return chartConfig;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                await _errorLoggingService.LogErrorAsync(
                    ex,
                    "GetChartConfigurationCommandHandler",
                    stopwatch.Elapsed.TotalMilliseconds
                );
                throw;
            }
        }
    }
}
