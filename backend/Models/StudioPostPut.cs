using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace backend.Models
{
    public class StudioPostPut
    {
        [JsonIgnore]
        public int Id { get; set; }

        [Required(ErrorMessage = "O tipo de estúdio é obrigatório.")]
        public string Type { get; set; } = string.Empty;

        [Required(ErrorMessage = "O preço de cobertura é obrigatório.")]
        [Range(0, double.MaxValue, ErrorMessage = "O preço deve ser um valor positivo.")]
        public double PriceCoverage { get; set; }

        [Required(ErrorMessage = "O ID da localização é obrigatório.")]
        public int LocationId { get; set; }

        [Required(ErrorMessage = "O ID do proprietário é obrigatório.")]
        public int Owner { get; set; }
    }
}
