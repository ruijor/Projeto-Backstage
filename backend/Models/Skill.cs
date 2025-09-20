using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class Skill
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required(ErrorMessage = "A categoria é obrigatória.")]
        public string Category { get; set; } = string.Empty;

        public string Instrument { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        [Range(0, 100, ErrorMessage = "A experiência deve ser entre 0 e 100 anos.")]
        public int Experience { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}
