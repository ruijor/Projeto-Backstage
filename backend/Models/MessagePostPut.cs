using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class MessagePostPut
    {
        [Required]
        public int UserId { get; set; }

        public int? UserRecipient { get; set; }

        public int? BandId { get; set; }

        [Required(ErrorMessage = "A mensagem não pode estar vazia.")]
        public string Content { get; set; } = string.Empty;
    }
}
