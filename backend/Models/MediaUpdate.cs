using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
    public class MediaUpdate
    {
        [Required]
        public string MediaType { get; set; } = string.Empty;

        [Required]
        public IFormFile File { get; set; }
    }
}