using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLogSystem.Models
{
    public class Event
    {
        public int EventId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int EventType { get; set; }
        public string Title { get; set; }
        public string CodeEvent { get; set; }
        public int CompanyId { get; set; }
        public string Message { get; set; }
        public int ApiEndpointId { get; set; }


        public SystemPoint ApiEndpoint { get; set; }

    }
}
