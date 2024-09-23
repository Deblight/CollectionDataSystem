using System.ComponentModel.DataAnnotations;

namespace DomainLogSystem.Models
{
    public class SystemPoint
    {
        [Key]
        public int SystemId { get; set; }
        public string ApiName { get; set; }
        public string EndpointUrl { get; set; }
        public string Authentication { get; set; }
        public string AuthenticationType { get; set; }
       
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
} 
