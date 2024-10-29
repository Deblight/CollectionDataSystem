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
        public int Type { get; set; }
        public int ApiEndpointId { get; set; }
        public DateTime CreatedDateLocal { get; set; }

        // Add SystemConnectorName for frontend display
        public string SystemConnectorName { get; set; }
    }

}
