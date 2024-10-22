namespace WebBlazorLogSystem.Models
{
    public class ChartModel
    {
        public string Title { get; set; }
        public string ChartType { get; set; }
        public string ChartId { get; set; }
        public LogFilter Filter { get; set; }
        public string Mode { get; set; }
        public List<LogModel> Logs { get; set; } = new List<LogModel>();
        //public List<SystemEventWeb> SystemEventsWeb { get; set; } = new List<SystemEventWeb>();
        public bool Saved { get; set; } = false; // New flag to track whether the chart has been saved
        public int ChartConfigurationId { get; set; } // Store the ChartConfiguration ID from the database
        public int UserId { get; set; } // User ID for saving the chart


    }
}
