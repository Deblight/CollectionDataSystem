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
        Task StartLiveUpdatesAsync(int intervalMinutes);
        void StopLiveUpdates();
    }
}
