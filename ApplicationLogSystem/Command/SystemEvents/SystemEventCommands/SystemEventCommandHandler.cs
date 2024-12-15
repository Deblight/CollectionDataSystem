using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Command.SystemEvents.Interface;
using ApplicationLogSystem.Command.SystemEvents.SystemEventCommands;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.SystemEvents
{
   public class SystemEventCommandHandler : ISystemEventHandler
{
    private readonly ISystemEventRepository _repository;
    private readonly INotificationService _notificationService;
    private readonly ILogger<SystemEventCommandHandler> _logger;


        public SystemEventCommandHandler(ISystemEventRepository repository, INotificationService notificationService, ILogger<SystemEventCommandHandler> logger)
    {
        _repository = repository;
        _notificationService = notificationService;
            _logger = logger;

    }

        public async Task CreateEvent(SystemEventCommand command)
        {
            try
            {
                var systemEvent = new SystemEvent
                {
                    Id = command.Id,
                    Title = command.Title,
                    CreatedDate = command.CreatedDate,
                    CreatedDateLocal = command.CreatedDateLocal != DateTime.MinValue
                        ? command.CreatedDateLocal
                        : command.CreatedDate.ToLocalTime(),
                    Description = command.Description,
                    Source = command.Source,
                    ReferenceId = command.ReferenceId,
                    ApiEndpointId = command.ApiEndpointId,
                    Type = command.Type,
                    SystemConnectorName = command.SystemConnectorName
                };

                await _repository.AddAsync(systemEvent);
                _logger.LogInformation("SystemEvent created and saved to database. ID: {Id}", systemEvent.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating SystemEvent.");
                throw;
            }
        }













        // Update SystemEvent
        public async Task<bool> UpdateAsync(SystemEventCommand command)
    {
        if (!command.SystemEventId.HasValue)
            throw new ArgumentException("SystemEventId must be provided for update operation.");

        var systemEvent = await _repository.GetByIdAsync(command.SystemEventId.Value);
        if (systemEvent == null)
            return false;

        systemEvent.Id = command.Id; // Update DanId if needed
        systemEvent.Title = command.Title;
        systemEvent.Description = command.Description;
        systemEvent.Source = command.Source;
        systemEvent.ReferenceId = command.ReferenceId;
        systemEvent.Type = command.Type;

        await _repository.UpdateAsync(systemEvent);
        return true;
    }

    // Delete SystemEvent
    public async Task<bool> DeleteAsync(int systemEventId)
    {
        var systemEvent = await _repository.GetByIdAsync(systemEventId);
        if (systemEvent == null)
            return false;

        await _repository.DeleteAsync(systemEvent);
        return true;
    }
}

}
