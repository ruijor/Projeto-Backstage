using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class EventParticipantController : ControllerBase
    {
        private readonly EventParticipantService _service;

        public EventParticipantController(EventParticipantService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var participants = _service.GetAll();
                return Ok(participants);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message, stack = ex.StackTrace
    });
            }
        }

        [HttpGet("{eventId}/{entityId}/{entityType}")]
        public IActionResult GetSpecificParticipant(int eventId, int entityId, string entityType)
        {
            var participants = _service.GetSpecificParticipant(eventId, entityId, entityType);
            return Ok(participants);
        }

        [HttpGet("event/{eventId}")]
        public IActionResult GetParticipants(int eventId)
        {
            var participants = _service.GetParticipantsByEventId(eventId);
            return Ok(participants);
        }

        [HttpGet("entity/{entityId}/{entityType}")]
        public IActionResult GetEventsByEntity(int entityId, string entityType)
        {
            var participants = _service.GetEventsParticipedByEntity(entityId, entityType);
            return Ok(participants);
        }

        [HttpPost]
        public IActionResult AddParticipant([FromBody] EventParticipant ep)
        {
                _service.AddParticipant(ep);
                return Ok(new { message = "Participante adicionado com sucesso!" });
            
        }


        [HttpPut]
        public IActionResult UpdateParticipant(int eventId, int entityId, string entityType, [FromBody] EventParticipant ep)
        {
            var existingParticipant = _service.GetSpecificParticipant(eventId, entityId, entityType);
            if (existingParticipant == null)
            {
                return NotFound();
            }

            _service.UpdateParticipantAccStatus(eventId, entityId, entityType, ep);
            return Ok(new { message = "Participante atualizado com sucesso!" });
        }

        [HttpDelete("{eventId}/{entityId}/{entityType}")]
        public IActionResult RemoveParticipant(int eventId, int entityId, string entityType)
        {
            var success = _service.RemoveParticipant(eventId, entityId, entityType);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
