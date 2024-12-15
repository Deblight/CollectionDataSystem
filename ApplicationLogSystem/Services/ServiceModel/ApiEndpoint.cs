using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.ServiceModel
{
    public class ApiEndpoint
    {
        public int ApiEndpointId { get; set; } // Primary key
        public string SystemConnectorName { get; set; } // Navn
    }
}
