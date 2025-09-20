using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BandMeetingController : ControllerBase
    {
        private readonly BandMeetingService _service;

        public BandMeetingController(BandMeetingService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var meetings = _service.GetAll();
            return Ok(meetings);
        }

        [HttpGet("{band_id}")]
        public IActionResult GetByBandId(int band_id)
        {
            var meetings = _service.GetByBandId(band_id);
            return Ok(meetings);
        }

        [HttpPost]
        public IActionResult Add(BandMeetingPostPut meeting)
        {
            // Verifica se o User e o Identity existem antes de acessar os claims
            if (User?.Identity == null || !User.Identity.IsAuthenticated)
            {
                return Unauthorized(new { message = "Usuário não autenticado." });
            }

            // Tenta obter o claim "userId"
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
            }

            // Verifica se o utilizador é fundador da banda
            var isFounder = _service.IsUserFounderOfBand(userId, meeting.BandId);
            if (!isFounder)
            {
                return StatusCode(403, new { message = "Você não tem permissão para criar reuniões para esta banda." });
            }

            // Adiciona a reunião
            _service.Add(meeting);
            return Ok(new { message = "Reunião criada com sucesso!" });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, BandMeetingPostPut meeting)
        {
            if (User?.Identity == null || !User.Identity.IsAuthenticated)
            {
                return Unauthorized(new { message = "Usuário não autenticado." });
            }

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
            }

            var bandMeeting = _service.GetById(id);
            if (bandMeeting == null)
            {
                return NotFound(new { message = "Reunião não encontrada." });
            }

            var isFounder = _service.IsUserFounderOfBand(userId, bandMeeting.BandId);
            if (!isFounder)
            {
                return StatusCode(403, new { message = "Você não tem permissão para editar esta reunião." });
            }

            _service.Update(id, meeting);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (User?.Identity == null || !User.Identity.IsAuthenticated)
            {
                return Unauthorized(new { message = "Usuário não autenticado." });
            }

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
            }

            var bandMeeting = _service.GetById(id);
            if (bandMeeting == null)
            {
                return NotFound(new { message = "Reunião não encontrada." });
            }

            var isFounder = _service.IsUserFounderOfBand(userId, bandMeeting.BandId);
            if (!isFounder)
            {
                return StatusCode(403, new { message = "Você não tem permissão para apagar esta reunião." });
            }

            _service.Delete(id);
            return Ok(new { message = "Reunião apagada com sucesso!" });
        }

    }
}

