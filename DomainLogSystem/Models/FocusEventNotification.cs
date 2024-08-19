using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLogSystem.Models
{
    public class FocusEventNotification
    {
        [Key]
        public int EventNotificationId { get; set; }
        public int? EventType { get; set; }
        public int UserId { get; set; }
        public DateTime TimestampStart { get; set; }
        public DateTime TimestampEnd { get; set; }
        public string CodeEvent { get; set; }
        public int? CompanyId { get; set; }

        public User? TheUser { get; set; }

    }
}
