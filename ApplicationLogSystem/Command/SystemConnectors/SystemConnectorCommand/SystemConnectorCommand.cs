using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.SystemConnectors.SystemConnectorCommand
{
    public class SystemConnectorDetailsCommand
    {
        public int? SystemId { get; set; } // System ID for opdatering og sletning
        public string Name { get; set; } // Navn på API
        public string ApiEndpoint { get; set; } // Endpoint URL
        public string CollectionApiEndpoint { get; set; }

        public string Authentication { get; set; } // Authentication token/key
        public string AuthenticationType { get; set; } // Type of authentication (cookie, token, etc.)
    }
}
