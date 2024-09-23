using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.ServiceModel
{
    public class ExternalSystemEventDTO
    {
        public int Id { get; set; }
        public int Type { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Source { get; set; }
        public int ReferenceId { get; set; }
    }
}
