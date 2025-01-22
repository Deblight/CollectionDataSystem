namespace WebBlazorLogSystem.Models
{
    public class SystemSignalRDTOUI
    {
        public DateTime IntervalStart { get; set; }
        public int Type { get; set; }
        public int Count { get; set; }
        public int ApiEndpointId { get; set; }
        public string SystemConnectorName { get; set; }
        public int SystemEventId { get; set; }
        public int LoopInterval { get; set; }

    }
}
