using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DomainLogSystem.Models
{
    public class ChartConfiguration
    {
        public int ChartConfigurationId { get; set; }
        public string ChartType { get; set; }  // E.g., Line, Bar, Pie
        public string Title { get; set; }
        public string Mode { get; set; }  // E.g., Custom, Semi, Live
        //public DateTime StartDate { get; set; }
        //public DateTime EndDate { get; set; }
        // Foreign key to the user
        public int UserId { get; set; }
        
        [JsonIgnore]
        public User User { get; set; }
    }

}
