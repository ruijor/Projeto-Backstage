using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BandController : ControllerBase
    {
        private readonly BandService _bandService;

        public BandController(BandService bandService)
        {
            _bandService = bandService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var bands = _bandService.GetAllBands();
            return Ok(bands);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var band = _bandService.GetBandById(id);
            if (band == null) return NotFound();
            return Ok(band);
        }

        [HttpPost]
        public IActionResult Add(BandPostPut band)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
            }

            _bandService.AddBand(band, userId);
            return Ok(new { message = "Banda criada com sucesso!" });
        }


        [HttpPut("{id}")]
        public IActionResult Update(int id, BandPostPut band)
        {
            // Obter o ID do user autenticado
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
            }

            // Verificar se o user é fundador da banda
            var isFounder = _bandService.IsUserFounderOfBand(userId, id);
            if (!isFounder)
            {
                return StatusCode(403, new { message = "Você não tem permissão para alterar esta banda." });
            }

            // Verificar se a banda existe
            var existingBand = _bandService.GetBandById(id);
            if (existingBand == null)
            {
                return NotFound(new { message = "Banda não encontrada." });
            }

            // Atualizar a banda
            _bandService.UpdateBand(id, band);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            // Obter o ID do user autenticado
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
            }

            // Verificar se o user é fundador da banda
            var isFounder = _bandService.IsUserFounderOfBand(userId, id);
            if (!isFounder)
            {
                return StatusCode(403, new { message = "Você não tem permissão para apagar esta banda." });
            }

            // Verificar se a banda existe
            var existingBand = _bandService.GetBandById(id);
            if (existingBand == null)
            {
                return NotFound(new { message = "Banda não encontrada." });
            }

            // Apagar a banda
            _bandService.DeleteBand(id);
            return Ok(new { message = "Banda apagada com sucesso!" });
        }

    }
}

