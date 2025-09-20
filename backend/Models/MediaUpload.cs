using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class MediaUpload
    {
        [Required]
        public int EntityId { get; set; }

        [Required]
        public string EntityType { get; set; } = string.Empty;

        [Required]
        public string MediaType { get; set; } = string.Empty;

        [Required]
        public IFormFile File { get; set; } // Ficheiro enviado pelo cliente
    }
}