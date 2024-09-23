using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLogSystem.Models
{
    public class Log
    {
        public int LogId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public string EventSource { get; set; }
        public int ErrorCode { get; set; }// Type -> ErrorCode
        public int Category { get; set; } // string -> int
        public string StackTrace { get; set; }
        public double ResponseTime { get; set; }
    }

}

