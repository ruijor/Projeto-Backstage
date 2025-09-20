using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class BandVacancy
    {
        public int Id { get; set; }

        public int BandId { get; set; }

        public string Category { get; set; } = string.Empty;

        public string Instrument { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public int Experience { get; set; }
    }
}

