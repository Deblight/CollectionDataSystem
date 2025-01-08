using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static DomainLogSystem.Models.SystemEvent;

namespace DomainLogSystem.Models
{
    public class ChartConfiguration
    {
        public int ChartConfigurationId { get; set; }
        public string ChartType { get; set; }  // E.g., Line, Bar, Pie
        public string Title { get; set; }
        public string Interval { get; set; }  // E.g., Custom, Semi, Live
        public string Size { get; set; }
        public int UserId { get; set; }
        public int Api { get; set; }
        public int Type { get; set; }
        [JsonIgnore]
        public User User { get; set; }
       
       
    }

}
