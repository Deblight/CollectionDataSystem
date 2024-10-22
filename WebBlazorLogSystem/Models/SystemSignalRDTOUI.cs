namespace WebBlazorLogSystem.Models
{
    public class SystemSignalRDTOUI
    {
        public int SystemEventId { get; set; }
        public int Type { get; set; } // Assuming Type is an int (cast the enum if needed)
        public int ApiEndpointId { get; set; }
        public DateTime CreatedDateLocal { get; set; }
    }
}
