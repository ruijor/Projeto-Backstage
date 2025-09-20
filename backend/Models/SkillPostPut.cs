using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class SkillPostPut
    {
        [Required(ErrorMessage = "O ID do usuário é obrigatório.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "A categoria é obrigatória.")]
        public string Category { get; set; } = string.Empty;

        public string Instrument { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        [Range(0, 100, ErrorMessage = "A experiência deve ser entre 0 e 100 anos.")]
        public int Experience { get; set; }
    }
}
