using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Queries.LogofOwnSystem.GetLog
{
    public class GetLogQuery
    {
        public int LogId { get; set; }

        public GetLogQuery(int logId)
        {
            LogId = logId;
        }
    }
}
