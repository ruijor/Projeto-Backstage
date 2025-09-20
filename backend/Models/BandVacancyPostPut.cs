using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class BandVacancyPostPut
    {
        [Required(ErrorMessage = "O ID da banda é obrigatório.")]
        public int BandId { get; set; }

        [Required(ErrorMessage = "A categoria é obrigatória.")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "O instrumento é obrigatório.")]
        public string Instrument { get; set; } = string.Empty;

        [Required(ErrorMessage = "O género é obrigatório.")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "A experiência é obrigatória.")]
        [Range(1, 50, ErrorMessage = "A experiência deve estar entre 1 e 50 anos.")]
        public int Experience { get; set; }
    }
}