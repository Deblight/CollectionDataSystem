using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Command.ChartConfigurations.Interface;
using ApplicationLogSystem.Services.Interface;
using DomainLogSystem.Models;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.ChartConfigurations.UpdateChartConfiguration
{
    public class UpdateChartConfigurationCommandHandler : IUpdateChartConfigurationHandler
    {
        private readonly IChartConfigurationRepository _repository;
        private readonly IErrorandWarningLoggingService _errorLoggingService;
        private readonly IEventLoggingService _eventLoggingService;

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
            var stopwatch = Stopwatch.StartNew();
            try
            {
                var chartConfig = await _repository.GetByIdAsync(command.ChartConfigurationId);
                if (chartConfig == null)
                {
                    stopwatch.Stop();
                    await _errorLoggingService.LogErrorAsync(
                        new ArgumentException($"Chart configuration with ID {command.ChartConfigurationId} not found."),
                        "UpdateChartConfigurationCommandHandler",
                        stopwatch.Elapsed.TotalMilliseconds
                    );
                    return false;
                }

                chartConfig.Title = command.Title;
                chartConfig.ChartType = command.ChartType;
                chartConfig.Interval = command.Interval;
                chartConfig.Size = command.Size;
                chartConfig.Api = command.Api;
                chartConfig.Type = command.Type;

                await _repository.UpdateAsync(chartConfig);

                stopwatch.Stop();
                double responseTime = stopwatch.Elapsed.TotalMilliseconds;

                await _eventLoggingService.LogEventAsync(
                    title: "Chart Configuration Updated",
                    description: $"Chart configuration with ID {command.ChartConfigurationId} was successfully updated.",
                    eventSource: "UpdateChartConfigurationCommandHandler",
                    successStatusKey: "OK",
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
                    "UpdateChartConfigurationCommandHandler",
                    stopwatch.Elapsed.TotalMilliseconds
                );
                throw;
            }
        }
    }
}
