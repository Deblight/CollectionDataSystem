using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLogSystem.Models
{
    public class SystemPoint
    {
        [Key]
        public int SystemId { get; set; }
        public string Name { get; set; }
        public string EndpointUrl { get; set; }
        public string Authentication { get; set; }
        public string AuthenticationType { get; set; }
        public string Description { get; set; }

        public ICollection<Event> Events { get; set; } = new List<Event>();

    }
}
