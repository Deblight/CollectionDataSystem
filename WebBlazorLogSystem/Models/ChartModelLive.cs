namespace WebBlazorLogSystem.Models
{
    public class ChartModelLive
    {
        public string ChartId { get; set; }
        public string ChartTitle { get; set; }
        public string ChartType { get; set; }
        public int UpdateIntervalMinutes { get; set; }

        // Properties for controlling which event types are displayed
        public bool ShowEvents { get; set; } = true;
        public bool ShowWarnings { get; set; } = true;
        public bool ShowErrors { get; set; } = true;
        public string ChartSize { get; set; }
        public int? LastUpdateMinute { get; set; }
        public int? ApiEndpointId { get; set; }

        // New property to store the selected source for the chart
        public string Source { get; set; } = "All"; // Default to "All" to show all sources
    }
}
