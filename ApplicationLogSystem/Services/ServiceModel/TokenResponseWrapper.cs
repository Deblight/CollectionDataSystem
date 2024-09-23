using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.ServiceModel
{
    public class TokenResponseWrapper
    {
        public TokenResponse JsonWebToken { get; set; }
        public bool NewSystemVersion { get; set; }
        public bool IsSuccess { get; set; }
        public int ErrorCode { get; set; }
        public Dictionary<string, object> ErrorParameters { get; set; }
    }
}
