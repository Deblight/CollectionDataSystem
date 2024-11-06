namespace WebBlazorLogSystem.Models
{
    public class SystemEventChart
    {
        public int SystemEventId { get; set; }
        public int Type { get; set; }
        public int ApiEndpointId { get; set; }
        public DateTime CreatedDateLocal { get; set; }
        public DateTime CreatedDate { get; set; } // UTC Date

        public string SystemConnectorName { get; set; }
    }
}
