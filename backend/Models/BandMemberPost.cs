using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class BandMemberPost
    {
        [Required(ErrorMessage = "O ID da banda é obrigatório.")]
        public int BandId { get; set; }

        [Required(ErrorMessage = "O ID do utilizador é obrigatório.")]
        public int UserId { get; set; }

        public bool Founder { get; set; } = false;
    }
}
