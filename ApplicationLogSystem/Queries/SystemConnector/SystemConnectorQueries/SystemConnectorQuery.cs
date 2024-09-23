using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.SystemConnector.SystemConnectorQueries
{
    public class SystemConnectorQuery
    {
        public int SystemId { get; set; } // System ID
        public string Name { get; set; } // API Name
        public string ApiEndpoint { get; set; } // API Endpoint
        public string CollectionApiEndpoint { get; set; }

        public string Authentication { get; set; } // Authentication Token/Key
        public string AuthenticationType { get; set; } // Type of Authentication (Cookie, Token, etc.)
    }
}
