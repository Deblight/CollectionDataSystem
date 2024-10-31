using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Services.ServiceModel
{
    public class TimeGroup
    {
        public string Key { get; set; }  // E.g., "09:15" for time intervals
        public int EventCount { get; set; }
        public int WarningCount { get; set; }
        public int ErrorCount { get; set; }
    }
}

