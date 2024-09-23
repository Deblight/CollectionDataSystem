using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLogSystem.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "Phone number must be 8 digits long")]
        public string PhoneNumber { get; set; }

        [Required]
        public byte[] PasswordHash { get; set; }

        [Required]
        public byte[] PasswordSalt { get; set; }
        public DateTime CreatedDate { get; set; }

        // Store the user's chart configurations
        public ICollection<ChartConfiguration> ChartConfigurations { get; set; } = new List<ChartConfiguration>();

        public ICollection<FocusEventNotification>? FocusEventNotifications { get; set; } = new List<FocusEventNotification>();
    }


}
