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
        public LogCategory Category { get; set; }
        public string StackTrace { get; set; }
        public double ResponseTime { get; set; }



        public enum LogCategory
        {
            Event = 1,
            Warning = 2,
            Error = 3
        }
    }

}

