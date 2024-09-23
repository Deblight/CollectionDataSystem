namespace WebBlazorLogSystem.Models
{
    public class SystemEventChart
    {
        public string Title { get; set; }
        public string ChartId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Mode { get; set; }
        public string ChartType { get; set; }
        public string SemiInterval { get; set; }


        public List<string> Labels { get; set; } = new List<string>();  // Holds the timestamps
        public List<int> EventData { get; set; } = new List<int>();  // Holds event counts
        public List<int> WarningData { get; set; } = new List<int>();  // Holds warning counts
        public List<int> ErrorData { get; set; } = new List<int>();
    }
}
