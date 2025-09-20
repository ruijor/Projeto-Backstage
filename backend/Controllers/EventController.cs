using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ControllerBase
    {
        private readonly EventService _eventService;

        public EventController(EventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var events = await _eventService.GetAllEventsAsync();
            return Ok(events);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var evt = await _eventService.GetEventByIdAsync(id);
            if (evt == null) return NotFound();
            return Ok(evt);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var events = await _eventService.GetEventsByUserIdAsync(userId);
            return Ok(events);
        }

        [HttpPost]
        public async Task<IActionResult> Create(EventPostPut evt)
        {
            var newEventId = await _eventService.CreateEventAsync(evt);
            return Ok(new { message = "Evento criado com sucesso", id = newEventId });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, EventPostPut evt)
        {
            try
            {
                // Obter o ID do user autenticado do token JWT
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int loggedUserId))
                {
                    return Unauthorized(new { message = "User não autenticado ou token inválido." });
                }

                // Verificar se o usuário autenticado é o proprietário do evento
                var existingEvent = await _eventService.GetEventByIdAsync(id);
                if (existingEvent == null)
                {
                    return NotFound(new { message = "Evento não encontrado." });
                }

                if (existingEvent.Owner != loggedUserId)
                {
                    return StatusCode(403, new { message = "Apenas o proprietário do evento pode atualizá-lo." });
                }

                // Atualizar o evento
                var result = await _eventService.UpdateEventAsync(id, loggedUserId, evt);
                if (!result)
                {
                    return NotFound(new { message = "Erro ao atualizar o evento." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno no servidor: {ex.Message}" });
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                // Obter o ID do user autenticado do token JWT
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int loggedUserId))
                {
                    return Unauthorized(new { message = "User não autenticado ou token inválido." });
                }

                // Verificar se o usuário autenticado é o proprietário do evento
                var existingEvent = await _eventService.GetEventByIdAsync(id);
                if (existingEvent == null)
                {
                    return NotFound(new { message = "Evento não encontrado." });
                }

                if (existingEvent.Owner != loggedUserId)
                {
                    return StatusCode(403, new { message = "Apenas o proprietário do evento pode deletá-lo." });
                }

                // Deletar o evento
                var result = await _eventService.DeleteEventAsync(id, loggedUserId);
                if (!result)
                {
                    return NotFound(new { message = "Erro ao deletar o evento." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno no servidor: {ex.Message}" });
            }
        }


    }
}
