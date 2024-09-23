using System.ComponentModel.DataAnnotations;

namespace DomainLogSystem.Models
{
    public class SystemConnector
    {
        [Key]
        public int SystemId { get; set; }
        // ApiName er en Custom navn som brugeren skriver ind for at få et overblik hvilket api det er
        public string Name { get; set; }
        public string ApiEndpoint { get; set; }
        // Authentication er selve koden eller cookien eller token for at få fat i dataen.
        public string CollectionApiEndpoint { get; set; }

        public string Authentication { get; set; }
        //AuthenticationType er typen af hvad Authentication er, altså om det er en Cookie eller et token eller noget andet der bliver gemt
        public string AuthenticationType { get; set; }
       
        public ICollection<SystemEvent> Events { get; set; } = new List<SystemEvent>();
    }
} 
