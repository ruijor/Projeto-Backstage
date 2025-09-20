using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class ServicePostPut
    {
        [Required(ErrorMessage = "O ID do proprietário é obrigatório.")]
        public int Owner { get; set; }

        [Required(ErrorMessage = "O preço do serviço é obrigatório.")]
        [Range(0, double.MaxValue, ErrorMessage = "O preço deve ser um valor positivo.")]
        public double Price { get; set; }

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        public string Description { get; set; } = string.Empty;
    }
}
