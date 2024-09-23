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
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
        public string EventSource { get; set; }
        public string Title { get; set; }
        public int ErrorCode { get; set; }
        public int CompanyId { get; set; }
        public string Message { get; set; }
        public int ApiEndpointId { get; set; }
        public string Description { get; set; }
        public int Category { get; set; }
        public string StackTrace { get; set; }
        public double ResponseTime { get; set; }


        public SystemPoint ApiEndpoint { get; set; }

    }
}
