using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class RatingPostPut
    {
        [Required]
        public int BookingId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating deve estar entre 1 e 5.")]
        public int RatingScore { get; set; }

        public string Comment { get; set; } = string.Empty;
    }
}