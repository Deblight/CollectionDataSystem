using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLogSystem.Models.Log;

namespace ApplicationLogSystem.Command.LogofOwnSystem.CreateLog
{
    public class CreateLogCommand
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public string EventSource { get; set; }
        public int ErrorCode { get; set; }
        public LogCategory Category { get; set; }
        public string StackTrace { get; set; }
        public double ResponseTime { get; set; } // Ny egenskab til at spore responstiden

        public CreateLogCommand(string title, string description, DateTime createdDate, string eventSource, int errorCode, string stackTrace, LogCategory category, double responseTime)
        {
            Title = title;
            Description = description;
            CreatedDate = createdDate;
            EventSource = eventSource;
            ErrorCode = errorCode;
            StackTrace = stackTrace;
            Category = category;
            ResponseTime = responseTime; // Tildel responstid
        }
    }
}
