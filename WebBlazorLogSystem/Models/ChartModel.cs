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
    }
}
