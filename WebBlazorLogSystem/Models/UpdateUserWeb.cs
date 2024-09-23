namespace WebBlazorLogSystem.Models
{
    public class UpdateUserWeb
    {
        public int UserId { get; set; }  // Assuming user IDs are integers
        public string Username { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }  // If you plan to allow password updates
    }
}
