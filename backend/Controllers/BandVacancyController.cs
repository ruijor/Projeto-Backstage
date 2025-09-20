using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BandVacancyController : ControllerBase
    {
        private readonly BandVacancyService _service;
        private readonly BandMemberService _bandMemberService;

        public BandVacancyController(BandVacancyService service, BandMemberService bandMemberService)
        {
            _service = service;
            _bandMemberService = bandMemberService;
        }

        // GET: Listar todas as vagas
        [HttpGet]
        public IActionResult GetAll()
        {
            var vacancies = _service.GetAll();
            return Ok(vacancies);
        }

        // GET by Id: Buscar uma vaga específica
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var vacancy = _service.GetById(id);
            if (vacancy == null) return NotFound("Vaga não encontrada.");
            return Ok(vacancy);
        }

        [HttpGet("band/{bandId}")]
        public IActionResult GetByBandId(int bandId)
        {
            var vacancy = _service.GetByBandId(bandId);
            if (vacancy == null) return NotFound("Vagas não encontradas.");
            return Ok(vacancy);
        }

        // POST: Adicionar uma nova vaga
        [HttpPost]
        public IActionResult Add(BandVacancyPostPut vacancy)
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "User não autenticado ou token inválido." });
            }

            var isFounder = _bandMemberService.IsUserFounderOfBand(userId, vacancy.BandId);
            if (!isFounder)
            {
                return StatusCode(403, new { message = "Apenas o fundador da banda pode criar vagas." });
            }

            if (!ModelState.IsValid) return BadRequest(ModelState);

            _service.Add(vacancy);
            return Ok(new { message = "Vaga de banda criada com sucesso!" });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, BandVacancyPostPut vacancy)
        {
            var existingVacancy = _service.GetById(id);
            if (existingVacancy == null) return NotFound("Vaga não encontrada.");

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
            }

            var isFounder = _bandMemberService.IsUserFounderOfBand(userId, existingVacancy.BandId);
            if (!isFounder)
            {
                return StatusCode(403, new { message = "Apenas o fundador da banda pode atualizar vagas." });
            }

            _service.Update(id, vacancy);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existingVacancy = _service.GetById(id);
            if (existingVacancy == null) return NotFound("Vaga não encontrada.");

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
            }

            var isFounder = _bandMemberService.IsUserFounderOfBand(userId, existingVacancy.BandId);
            if (!isFounder)
            {
                return StatusCode(403, new { message = "Apenas o fundador da banda pode remover vagas." });
            }

            _service.Delete(id);
            return NoContent();
        }
    }
}
