using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BandMemberController : ControllerBase
    {
        private readonly BandMemberService _service;

        public BandMemberController(BandMemberService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var members = _service.GetAll();
            return Ok(members);
        }

        [HttpGet("{band_id}")]
        public IActionResult GetMembersByBandID(int band_id)
        {
            var members = _service.GetMembersByBandID(band_id);
            if (members == null) return NotFound();
            return Ok(members);
        }

        [HttpGet("/user/{user_id}")]
        public IActionResult GetMembersByUserID(int user_id)
        {
            var members = _service.GetMembersByUserID(user_id);
            if (members == null) return NotFound();
            return Ok(members);
        }

        [HttpPost]
        public IActionResult Add(BandMemberPost member)
        {
            // Obter o ID do user autenticado
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "user não autenticado ou token inválido." });
            }

            // Verificar se o user logado é fundador da banda
            var isFounder = _service.IsUserFounderOfBand(userId, member.BandId);
            if (!isFounder)
            {
                return StatusCode(403, new { message = "Apenas o fundador da banda pode adicionar membros." });
            }

            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                _service.Add(member);
                return Ok(new { message = "Membro adicionado à banda com sucesso!" });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete]
        public IActionResult Delete([FromQuery] int bandId, [FromQuery] int userId)
        {
            // Obter o ID do user autenticado
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int loggedUserId))
            {
                return Unauthorized(new { message = "user não autenticado ou token inválido." });
            }

            // Verificar se o user logado é fundador da banda
            var isFounder = _service.IsUserFounderOfBand(loggedUserId, bandId);
            if (!isFounder)
            {
                return StatusCode(403, new { message = "Apenas o fundador da banda pode remover membros." });
            }

            _service.Delete(bandId, userId);
            return NoContent();
        }
    }
}
