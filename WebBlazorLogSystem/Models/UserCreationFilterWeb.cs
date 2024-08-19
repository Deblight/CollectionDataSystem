namespace WebBlazorLogSystem.Models
{
    public class UserCreationFilterWeb
    {
        public DateTime StartDate { get; set; } = DateTime.MinValue;
        public DateTime EndDate { get; set; } = DateTime.MaxValue;
    }
}
