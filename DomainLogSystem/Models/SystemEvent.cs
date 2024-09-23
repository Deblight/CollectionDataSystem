using System;
using System.ComponentModel.DataAnnotations;

namespace DomainLogSystem.Models
{
    public class SystemEvent
    {
        [Key]
        public int SystemEventId { get; set; } // Primær nøgle

        // "type": 1 - Representerer kategorien af hændelsen, bruger enum for bedre læsbarhed
        public SystemEventCategory Type { get; set; }

        public int Id { get; set; }

        // "createdDate": "2024-05-01T00:00:02.6912581" - Hvornår hændelsen blev oprettet
        public DateTime CreatedDate { get; set; }

        // "title": "Create meter value" - Navn på hændelsen
        public string Title { get; set; }

        // "description": "New meter value received. Last value: 354,50, New value: 354,5" - Beskrivelse af hændelsen
        public string Description { get; set; }

        // "source": "CreateMeterValue" - Hvor i koden hændelsen skete
        public string Source { get; set; }

        // "ref1": 417 - Reference ID, f.eks. Company ID
        public int ReferenceId { get; set; }
        public DateTime CreatedDateLocal { get; set; }

        // Udkommenterede felter, som ikke længere bruges:
        // public int ErrorCode { get; set; } // Specific error code, e.g., 400
        // public int CompanyId { get; set; } // ID for the company related to the event
        // public string StackTrace { get; set; } // StackTrace for logging purposes
        // public double ResponseTime { get; set; } // The time taken to fetch/respond

        // Foreign Key til SystemConnector
        public int ApiEndpointId { get; set; }

        // Navigation property
        public SystemConnector ApiEndpoint { get; set; }

        public enum SystemEventCategory
        {
            Event = 1,
            Warning = 2,
            Error = 3
        }
    }
}
