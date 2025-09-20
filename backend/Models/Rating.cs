using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class Rating
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating deve estar entre 1 e 5.")]
        public int RatingScore { get; set; }

        public string Comment { get; set; } = string.Empty;
    }
}