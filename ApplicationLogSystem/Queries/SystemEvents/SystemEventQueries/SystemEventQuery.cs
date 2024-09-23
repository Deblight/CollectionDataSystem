using DomainLogSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ApplicationLogSystem.Queries.SystemEvents.SystemEventQueries
{
    public class SystemEventQuery
    {
        public int SystemEventId { get; set; }
        public int Id { get; set; }

        public SystemEvent.SystemEventCategory Type { get; set; }
        public DateTime CreatedDate { get; set; } // UTC Date
        public DateTime CreatedDateLocal { get; set; } // Local Date

        public string Title { get; set; }
        public string Description { get; set; }
        public string Source { get; set; }
        public int ReferenceId { get; set; }
        public int ApiEndpointId { get; set; }
    }
}
