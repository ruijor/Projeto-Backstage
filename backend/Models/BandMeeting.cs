namespace backend.Models
{
    public class BandMeeting
    {
        public int Id { get; set; }
        public int BandId { get; set; }
        public int CreatedBy { get; set; }
        public int LocationId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool Public { get; set; }
    }
}

