using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
    public class Media
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EntityId { get; set; }

        [Required]
        public string EntityType { get; set; } = string.Empty;

        [Required]
        public string MediaType { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        public byte[] FileData { get; set; }
    }
}