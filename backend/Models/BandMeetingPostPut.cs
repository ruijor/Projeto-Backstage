using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class BandMeetingPostPut
    {
        [Required]
        public int BandId { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        [Required]
        public int LocationId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public bool Public { get; set; }
    }
}


