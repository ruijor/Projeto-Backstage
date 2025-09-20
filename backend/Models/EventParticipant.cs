namespace backend.Models
{
    public class EventParticipant
    {
        public int EventId { get; set; }
        public int EntityId { get; set; }
        public string EntityType { get; set; } = string.Empty;
        public bool Accepted { get; set; }
        public bool Public { get; set; } = true;
    }
}
