namespace WebBlazorLogSystem.Models
{
    public class ChartConfigurationWeb
    {
        public int ChartConfigurationId { get; set; }
        public string ChartType { get; set; }  // E.g., Line, Bar, Pie
        public string Title { get; set; }
        public string Interval { get; set; }  // E.g., Custom, Semi, Live
        public string Size { get; set; }
        public int UserId { get; set; }
        public int Api { get; set; }
        public int Type { get; set; }

    }
}
