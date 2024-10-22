using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.ServiceModel
{
    public class SystemSignalRDTO
    {
        public int SystemEventId { get; set; }
        public int Type { get; set; } // Assuming Type is an int (cast the enum if needed)
        public int ApiEndpointId { get; set; }
        public DateTime CreatedDateLocal { get; set; }
    }
}
