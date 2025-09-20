using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class BandMember
    {
        public int BandId { get; set; }
        public int UserId { get; set; }

        public bool Founder { get; set; } = false;
    }
}
