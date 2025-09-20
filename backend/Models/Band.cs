using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class Band
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "O nome da banda é obrigatório.")]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}

