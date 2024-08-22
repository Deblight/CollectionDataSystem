using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLogSystem.Command.LogofOwnSystem.CreateLog
{
    public class CreateLogCommand
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public string EventSource { get; set; }
        public int Type { get; set; }
        public string Category { get; set; }
        public string StackTrace { get; set; }

        public CreateLogCommand(string title, string description, DateTime createdDate, string eventSource, int type, string stackTrace, string category)
        {
            Title = title;
            Description = description;
            CreatedDate = createdDate;
            EventSource = eventSource;
            Type = type;
            StackTrace = stackTrace;
            Category = category;
        }
    }
}
