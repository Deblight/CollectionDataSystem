using ApplicationLogSystem.Services.ServiceModel;
using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.Interface
{
    public interface ILiveEventService
    {
        Task CreateEventAsync(SystemEvent systemEvent);

        // Den gamle metode, allerede brugt af dit system:
        Task StartLiveUpdatesAsync(int intervalMinutes);

        // Ny overload, der muliggør at vælge et bestemt API Endpoint:
        Task StartLiveUpdatesAsync(int intervalMinutes, int? apiEndpointId);

        void StopLiveUpdates();
    }
}

