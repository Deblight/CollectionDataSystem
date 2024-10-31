using ApplicationLogSystem.Services.ServiceModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ApplicationLogSystem.Services.Interface;

public class SystemEventServiceApplication : ISystemEventServiceApplication
{
    private readonly ISystemEventRepository _repository;

    public SystemEventServiceApplication(ISystemEventRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<SystemSignalRDTO>> GetHistoricalEventsAsync(
    DateTime? endTime,
    int intervalMinutes,
    int? apiEndpointId = null)
    {
        endTime ??= DateTime.Now;
        DateTime startTime = endTime.Value.AddMinutes(-GetLookBackMinutes(intervalMinutes));

        // Returnér data, som nu indeholder SystemEventId fra repository
        return await _repository.GetEventsByIntervalAsync(startTime, endTime.Value, apiEndpointId);
    }



    private int GetLookBackMinutes(int intervalMinutes)
    {
        return intervalMinutes switch
        {
            1 => 10,     // 10 minutes
            5 => 30,     // 30 minutes
            10 => 60,    // 1 hour
            15 => 180,   // 3 hours
            30 => 360,   // 6 hours
            60 => 1440,  // 24 hours
            _ => 10      // Default
        };
    }
}
