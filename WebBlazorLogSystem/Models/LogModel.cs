namespace WebBlazorLogSystem.Models
{
    public class LogModel
    {
        public int LogId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public string EventSource { get; set; }
        public int ErrorCode { get; set; }
        public int Category { get; set; }
        public string StackTrace { get; set; }
        public double ResponseTime { get; set; }
    }

}
