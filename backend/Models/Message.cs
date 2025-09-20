namespace backend.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int? BandId { get; set; }
        public int UserId { get; set; }
        public int? UserRecipient { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }
}
