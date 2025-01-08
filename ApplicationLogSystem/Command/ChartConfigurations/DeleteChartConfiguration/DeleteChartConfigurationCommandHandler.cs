using ApplicationLogSystem.Command.ChartConfigurations.Interface;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.Interface;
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
            var stopwatch = Stopwatch.StartNew();
            try
            {
                var chartConfig = await _repository.GetByIdAsync(command.ChartConfigurationId);
                if (chartConfig == null)
                {
                    stopwatch.Stop();
                    await _errorLoggingService.LogErrorAsync(
                        new ArgumentException($"Chart configuration with ID {command.ChartConfigurationId} not found."),
                        "DeleteChartConfigurationCommandHandler",
                        stopwatch.Elapsed.TotalMilliseconds
                    );
                    return false;
                }

                await _repository.DeleteAsync(chartConfig);

                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                await _eventLoggingService.LogEventAsync(
                    title: "Chart Configuration Deleted",
                    description: $"Chart configuration with ID {command.ChartConfigurationId} was successfully deleted.",
                    eventSource: "DeleteChartConfigurationCommandHandler",
                    successStatusKey: "NoContent",
                    category: Log.LogCategory.Event,
                    responseTime: responseTime
                );

                return true;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                await _errorLoggingService.LogErrorAsync(
                    ex,
                    "DeleteChartConfigurationCommandHandler",
                    stopwatch.Elapsed.TotalMilliseconds
                );
                throw;
            }
        }
    }
}
