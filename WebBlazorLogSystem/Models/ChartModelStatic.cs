namespace WebBlazorLogSystem.Models
{
    public class ChartModelStatic
    {
        public string ChartId { get; set; } // Unique ID for the chart
        public string ChartTitle { get; set; } // Title of the chart
        public string ChartType { get; set; } // Type of chart (e.g., bar, line)
        public List<string> Labels { get; set; } = new List<string>(); // Labels for the X-axis
        public List<int> Data { get; set; } = new List<int>(); // Data for the selected type

        public bool ShowEvents { get; set; } = true;
        public bool ShowWarnings { get; set; } = true;
        public bool ShowErrors { get; set; } = true;
    }
   

}
