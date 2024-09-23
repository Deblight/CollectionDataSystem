namespace WebBlazorLogSystem.Models
{
    public class LogFilterDataGridView
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Category { get; set; } // Empty string means "All categories"
    }
}
