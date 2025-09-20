using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class QualificationPostPut
    {
        [Required(ErrorMessage = "O ID da skill é obrigatório.")]
        public int SkillId { get; set; }

        [Required(ErrorMessage = "O nome da empresa é obrigatório.")]
        public string Company { get; set; } = string.Empty;
    }
}
