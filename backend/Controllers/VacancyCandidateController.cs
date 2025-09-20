using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class VacancyCandidateController : ControllerBase
    {
        private readonly VacancyCandidateService _service;

        public VacancyCandidateController(VacancyCandidateService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var candidates = _service.GetAll();
            return Ok(candidates);
        }

        [HttpPost]
        public IActionResult Add(VacancyCandidatePost candidate)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                _service.Add(candidate);
                return Ok(new { message = "Candidatura criada com sucesso!" });
            }
            catch (Exception ex)
            {
                return Conflict(new { error = ex.Message });
            }
        }

        [HttpPut]
        public IActionResult Update([FromBody] VacancyCandidatePost candidate)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                _service.Update(candidate);
                return Ok(new { message = "Estado da candidatura atualizado com sucesso!" });
            }
            catch (Exception ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }


        [HttpDelete("{vacancyId}/{userId}")]
        public IActionResult Delete(int vacancyId, int userId)
        {
            _service.Delete(vacancyId, userId);
            return NoContent();
        }
    }
}
