using DomainLogSystem.Models;
using ApplicationLogSystem.Services.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.LogofOwnSystem.Interface
{
    
        public interface INotificationService
        {
            Task NotifyLogCreatedAsync(Log log);
        Task NotifySystemEventCreatedAsync(SystemSignalRDTO systemEventUpdate);
    }

}
