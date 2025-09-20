using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MediaController : ControllerBase
    {
        private readonly MediaService _mediaService;

        public MediaController(MediaService mediaService)
        {
            _mediaService = mediaService;
        }

        [HttpGet("view")]
        public async Task<IActionResult> ViewMedia(int id)
        {
            var media = await _mediaService.GetMediaByIdAsync(id);
            if (media == null)
                return NotFound();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "files", media.Name);
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = GetContentTypeFromName(media.Name);
            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

            return File(fileBytes, contentType);
        }

        [HttpGet("url")]
        public async Task<IActionResult> GetMediaUrl(int id)
        {
            var media = await _mediaService.GetMediaByIdAsync(id);
            if (media == null)
                return NotFound();

            var url = $"{Request.Scheme}://{Request.Host}/files/{media.Name}";
            return Ok(new { url });
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetAllMedia(int entityId, string entityType)
        {
            var mediaList = await _mediaService.GetAllMediaAsync(entityId, entityType);
            return Ok(mediaList.Select(m => new
            {
                m.Id,
                m.Name,
                m.MediaType,
                m.EntityId,
                m.EntityType
            }));
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadMedia([FromForm] MediaUpload mediaUpload)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".mp4", ".mp3" };
            var extension = Path.GetExtension(mediaUpload.File.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
                return BadRequest(new { message = "Tipo de ficheiro não permitido." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _mediaService.AddMediaAsync(mediaUpload);
            return Ok(new { message = "Ficheiro carregado com sucesso!" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMedia(int id, [FromForm] MediaUpdate mediaUpdate)
        {
            var updated = await _mediaService.UpdateMediaAsync(id, mediaUpdate);
            if (!updated)
                return NotFound();

            return Ok(new { message = "Ficheiro atualizado com sucesso!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedia(int id)
        {
            var result = await _mediaService.DeleteMediaAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        private string GetContentTypeFromName(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".mp4" => "video/mp4",
                ".mp3" => "audio/mpeg",
                _ => "application/octet-stream",
            };
        }
    }
}
