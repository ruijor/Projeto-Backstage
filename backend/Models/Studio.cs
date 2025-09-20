namespace backend.Models
{
    public class Studio
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public double PriceCoverage { get; set; }
        public int LocationId { get; set; }
        public int Owner { get; set; }
    }
}
