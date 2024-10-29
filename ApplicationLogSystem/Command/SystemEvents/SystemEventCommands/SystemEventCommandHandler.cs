using ApplicationLogSystem.Command.LogofOwnSystem.Interface;
using ApplicationLogSystem.Command.SystemEvents.Interface;
using ApplicationLogSystem.Command.SystemEvents.SystemEventCommands;
using ApplicationLogSystem.IRepository;
using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using System;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.SystemEvents
{
   public class SystemEventCommandHandler : ISystemEventHandler
{
    private readonly ISystemEventRepository _repository;
    private readonly INotificationService _notificationService;

        public SystemEventCommandHandler(ISystemEventRepository repository, INotificationService notificationService)
    {
        _repository = repository;
        _notificationService = notificationService;

    }

        public async Task<int> CreateAsync(SystemEventCommand command)
        {
            var systemEvent = new SystemEvent
            {
                Id = command.Id,
                Title = command.Title,
                CreatedDate = command.CreatedDate,
                CreatedDateLocal = command.CreatedDateLocal != DateTime.MinValue ? command.CreatedDateLocal : command.CreatedDate.ToLocalTime(),
                Description = command.Description,
                Source = command.Source,
                ReferenceId = command.ReferenceId,
                ApiEndpointId = command.ApiEndpointId,
                Type = command.Type,
                SystemConnectorName = command.SystemConnectorName
            };

            await _repository.AddAsync(systemEvent);

            Console.WriteLine($"SystemEvent created with ID: {systemEvent.SystemEventId}");

            // Trigger SignalR notification
            var systemEventDto = new SystemSignalRDTO
            {
                SystemEventId = systemEvent.SystemEventId,
                Type = (int)systemEvent.Type,
                ApiEndpointId = systemEvent.ApiEndpointId,
                CreatedDateLocal = systemEvent.CreatedDateLocal,
                SystemConnectorName = systemEvent.SystemConnectorName // Set SystemConnectorName from the related SystemConnector

            };

            await _notificationService.NotifySystemEventCreatedAsync(systemEventDto);

            return systemEvent.SystemEventId;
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
