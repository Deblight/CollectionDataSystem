namespace WebBlazorLogSystem.Models
{
    public class SystemSignalRDTOUI
    {
        public int SystemEventId { get; set; }
        public int Type { get; set; }
        public int ApiEndpointId { get; set; }
        public DateTime CreatedDateLocal { get; set; }
        public string SystemConnectorName { get; set; } // Add SystemConnectorName for frontend filtering
    }
}
