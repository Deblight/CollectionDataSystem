using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.SystemEvents.SystemEventQueries
{
    public class SystemEventQueryGrafData
    {
        public int SystemEventId { get; set; }
        public SystemEvent.SystemEventCategory Type { get; set; }
        public int ApiEndpointId { get; set; }
        public DateTime CreatedDateLocal { get; set; }
        public string SystemConnectorName { get; set; }
    }
}
