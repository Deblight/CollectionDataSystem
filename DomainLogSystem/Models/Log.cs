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
        public int Type { get; set; }
    }

}

