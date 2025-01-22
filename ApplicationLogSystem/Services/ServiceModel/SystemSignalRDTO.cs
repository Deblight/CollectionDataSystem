using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.ServiceModel
{
    public class SystemSignalRDTO
    {
        public DateTime IntervalStart { get; set; } // Starttid for intervallet
        public int Type { get; set; }               // Hændelsestype (event, warning, error)
        public int Count { get; set; }              // Antal hændelser i intervallet
        public int ApiEndpointId { get; set; }      // ID for API endpoint
        public string SystemConnectorName { get; set; } // Navn for frontend-visning
        public int SystemEventId { get; set; } // Add this if needed
        public int LoopInterval { get; set; }

    }

}
