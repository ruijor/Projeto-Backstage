using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using System.Linq;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StudioController : ControllerBase
    {
        private readonly StudioService _studioService;

        public StudioController(StudioService studioService)
        {
            _studioService = studioService;
        }

        // Helper method to get authenticated user's ID
        private int? GetAuthenticatedUserId()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return null; // Return null if user ID is not available
            }
            return userId;
        }

        [HttpGet]
        public ActionResult<List<Studio>> GetAllStudios()
        {
            var studios = _studioService.GetAllStudios();
            return Ok(studios);
        }

        [HttpGet("{id}")]
        public ActionResult<Studio> GetStudioById(int id)
        {
            var studio = _studioService.GetStudioById(id);
            if (studio == null)
            {
                return NotFound();
            }
            return Ok(studio);
        }

        [HttpGet("user/{userId}")]
        public IActionResult GetStudioByUserId(int userId)
        {
            try
            {
                var studios = _studioService.GetStudioByUserId(userId);

                if (studios == null || !studios.Any())
                {
                    return NotFound(new { message = "Nenhum estúdio encontrado para este utilizador." });
                }

                return Ok(studios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro ao buscar estúdios do utilizador.", error = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult AddStudio([FromBody] StudioPostPut studio)
        {
            var newStudioId = _studioService.AddStudio(studio);
            return Ok(new
            {
                message = "Studio criado com sucesso!",
                id = newStudioId
            });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudio(int id, [FromBody] StudioPostPut studio)
        {
            var userId = GetAuthenticatedUserId();
            if (userId == null)
            {
                return Unauthorized(new { message = "Usuário não autenticado." });
            }

            var existingStudio = _studioService.GetStudioById(id);
            if (existingStudio == null)
            {
                return NotFound(new { message = "Estúdio não encontrado." });
            }

            // Check if the logged-in user is the owner
            if (existingStudio.Owner != userId)
            {
                return StatusCode(403, new { message = "Não tem permissão para atualizar este estúdio." });
            }

            _studioService.UpdateStudio(id, studio);
            return Ok(new { message = "Studio atualizado com sucesso!" });
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteStudio(int id)
        {
            var userId = GetAuthenticatedUserId();
            if (userId == null)
            {
                return Unauthorized(new { message = "Usuário não autenticado." });
            }

            var existingStudio = _studioService.GetStudioById(id);
            if (existingStudio == null)
            {
                return NotFound();
            }

            // Check if the logged-in user is the owner
            if (existingStudio.Owner != userId)
            {
                return StatusCode(403, new { message = "Você não tem permissão para apagar este estúdio." });
            }

            _studioService.DeleteStudio(id);
            return Ok(new { message = "Studio apagado com sucesso!" });
        }
    }
}
