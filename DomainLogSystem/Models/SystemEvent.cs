using System;
using System.ComponentModel.DataAnnotations;

namespace DomainLogSystem.Models
{
    public class SystemEvent
    {
        [Key]
        public int SystemEventId { get; set; }

        public SystemEventCategory Type { get; set; }
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Source { get; set; }
        public int ReferenceId { get; set; }
        public DateTime CreatedDateLocal { get; set; }

        // Foreign Key
        public int ApiEndpointId { get; set; }

        // Navigation property to SystemConnector
        public SystemConnector ApiEndpoint { get; set; }

        // This new property will hold the name of the SystemConnector
        public string SystemConnectorName { get; set; }

        public enum SystemEventCategory
        {
            Event = 1,
            Warning = 2,
            Error = 3
        }
    }
}
