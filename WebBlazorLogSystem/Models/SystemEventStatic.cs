namespace WebBlazorLogSystem.Models
{
    public class SystemEventStatic
    {
        public int SystemEventId { get; set; }
        public int Type { get; set; }
        public int ApiEndpointId { get; set; }
        public DateTime CreatedDateLocal { get; set; }
        public string SystemConnectorName { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Count { get; set; } // Antal hændelser i intervallet
    }
}
