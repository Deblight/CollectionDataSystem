namespace WebBlazorLogSystem.Models
{
    public class LiveChartModel
    {
        public string ChartId { get; set; }
        public string ChartType { get; set; }
        public int IntervalMinutes { get; set; } // Interval in minutes (1, 5, 10, 30, 60)
        public string ChartTitle { get; set; } // Add this property to store the chart title
        public int HistoryMinutes { get; set; } // Tilføj denne linje for at inkludere HistoryMinutes

        public int EventCount { get; set; } // Event count for the chart
        public int WarningCount { get; set; } // Warning count for the chart
        public int ErrorCount { get; set; } // Error count for the chart

    }
}
