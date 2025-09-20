using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace backend.Models
{
    public class LocationPostPut
    {

        [JsonIgnore]
        public int ID { get; set; }

        [JsonIgnore]
        public string district { get; set; } = string.Empty;

        [JsonIgnore]
        public string municipality { get; set; } = string.Empty;

        [JsonIgnore]
        public string locality { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Código Postal é obrigatório.")]
        [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O Código Postal deve estar no formato 1234-567.")]
        public string postcode { get; set; } = string.Empty;

        [JsonIgnore]
        public string street { get; set; } = string.Empty;

    }
}
