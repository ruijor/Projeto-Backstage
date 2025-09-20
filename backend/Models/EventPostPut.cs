namespace backend.Models
{
    public class EventPostPut
    {
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Type { get; set; } = string.Empty;
        public int LocationId { get; set; }
        public int BandLimit { get; set; }
        public int Owner { get; set; }
    }
}
