using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.SystemEvents.SystemEventCommands
{
    public class SystemEventCommand
    {
        public int? SystemEventId { get; set; }
        public string Title { get; set; }
        public int Id { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime CreatedDateLocal { get; set; } // Local time (computed)
        public string SystemConnectorName { get; set; }

        public string Description { get; set; }
        public string Source { get; set; }
        public int ReferenceId { get; set; }
        public int ApiEndpointId { get; set; }
        public SystemEvent.SystemEventCategory Type { get; set; }
    }
}
