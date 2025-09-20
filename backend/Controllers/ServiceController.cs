using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceController : ControllerBase
    {
        private readonly ServiceService _serviceService;

        public ServiceController(ServiceService serviceService)
        {
            _serviceService = serviceService;
        }

        [HttpGet]
        public ActionResult<List<Service>> GetAllServices()
        {
            var services = _serviceService.GetAllServices();
            return Ok(services);
        }

        [HttpGet("{id}")]
        public ActionResult<Service> GetServiceById(int id)
        {
            var service = _serviceService.GetServiceById(id);
            if (service == null)
                return NotFound();

            return Ok(service);
        }

        [HttpPost]
        public IActionResult AddService([FromBody] ServicePostPut service)
        {
            _serviceService.AddService(service);
            return Ok(new { message = "Serviço criado com sucesso!" });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateService(int id, [FromBody] ServicePostPut service)
        {
            var existing = _serviceService.GetServiceById(id);
            if (existing == null)
                return NotFound();

            //VERIFICATION----------------
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
            }

            if (userId != service.Owner)
            {
                return StatusCode(403, new { message = "Você não tem permissão para editar este serviço." });
            }
            //------------------------------

            _serviceService.UpdateService(id, service);
            return Ok(new { message = "Serviço atualizado com sucesso!" });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteService(int id)
        {
            //"existing" contém os dados do serviço, portanto basta comparar o owner ao userId
            var existing = _serviceService.GetServiceById(id);
            if (existing == null)
                return NotFound();

            //VERIFICATION----------------
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
            }
            
            if (userId != existing.Owner)
            {
                return StatusCode(403, new { message = "Você não tem permissão para editar este serviço." });
            }
            //------------------------------

            _serviceService.DeleteService(id);
            return Ok(new { message = "Serviço removido com sucesso!" });
        }
    }
}
