using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MessageController : ControllerBase
    {
        private readonly MessageService _service;

        public MessageController(MessageService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var messages = _service.GetAll();
            return Ok(messages);
        }

        [HttpGet("private/{user1}/{user2}")]
        public IActionResult GetPrivate(int user1, int user2)
        {
            var messages = _service.GetPrivateMessages(user1, user2);
            return Ok(messages);
        }

        [HttpGet("band/{bandId}")]
        public IActionResult GetBandMessages(int bandId)
        {
            var messages = _service.GetBandMessages(bandId);
            return Ok(messages);
        }

        [HttpPost]
        public IActionResult Send([FromBody] MessagePostPut message)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _service.SendMessage(message);
            return Ok(new { message = "Mensagem enviada com sucesso!" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok(new { message = "Mensagem apagada com sucesso!" });
        }
    }
}
