using DomainLogSystem.Models;

namespace WebBlazorLogSystem.Models
{
    public class SystemEventWeb
    {
        public int? SystemEventId { get; set; }
        public string Title { get; set; }
        public int Id { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime CreatedDateLocal { get; set; }
        public string Description { get; set; }
        public string Source { get; set; }
        public int ReferenceId { get; set; }
        public int ApiEndpointId { get; set; }
        public SystemEvent.SystemEventCategory Type { get; set; }

    }
}
