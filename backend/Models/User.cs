using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class User
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "O nome de utilizador é obrigatório.")]
        public string Username { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;

        [Range(1, 120, ErrorMessage = "A idade deve estar entre 1 e 120 anos.")]
        public int? Age { get; set; }

        public string Objective { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        public string PasswordHash { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int? LocationId { get; set; }  // Chave estrangeira

        [ForeignKey("LocationId")]
        public Location? Location { get; set; } // Relacionamento com Location
    }
}
