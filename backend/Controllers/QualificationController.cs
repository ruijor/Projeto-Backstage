using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QualificationController : ControllerBase
    {
        private readonly QualificationService _service;

        public QualificationController(QualificationService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var qualifications = _service.GetAll();
            return Ok(qualifications);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var qualification = _service.GetById(id);
            if (qualification == null) return NotFound();
            return Ok(qualification);
        }

        [HttpPost]
        public IActionResult Add([FromBody] QualificationPostPut qualification)
        {
            try
            {
                // Obter o ID do usuário autenticado do token JWT
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int loggedUserId))
                {
                    return Unauthorized(new { message = "User não autenticado ou token inválido." });
                }

                // Verificar se o user logado é o proprietário da skill associada
                if (!_service.IsSkillOwnedByUser(qualification.SkillId, loggedUserId))
                {
                    return StatusCode(403, new { message = "Você não tem permissão para adicionar esta qualificação." });
                }

                if (!ModelState.IsValid) return BadRequest(ModelState);

                _service.Add(qualification);
                return Ok(new { message = "Qualificação adicionada com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno no servidor: {ex.Message}" });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] QualificationPostPut qualification)
        {
            try
            {
                // Obter o ID do usuário autenticado do token JWT
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int loggedUserId))
                {
                    return Unauthorized(new { message = "User não autenticado ou token inválido." });
                }

                var existing = _service.GetById(id);
                if (existing == null)
                {
                    return NotFound(new { message = "Qualificação não encontrada." });
                }

                // Verificar se o user logado é o proprietário da skill associada
                if (!_service.IsSkillOwnedByUser(existing.SkillId, loggedUserId))
                {
                    return StatusCode(403, new { message = "Você não tem permissão para atualizar esta qualificação." });
                }

                _service.Update(id, qualification);
                return Ok(new { message = "Qualificação atualizada com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno no servidor: {ex.Message}" });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                // Obter o ID do usuário autenticado do token JWT
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int loggedUserId))
                {
                    return Unauthorized(new { message = "User não autenticado ou token inválido." });
                }

                var existing = _service.GetById(id);
                if (existing == null)
                {
                    return NotFound(new { message = "Qualificação não encontrada." });
                }

                // Verificar se o user logado é o proprietário da skill associada
                if (!_service.IsSkillOwnedByUser(existing.SkillId, loggedUserId))
                {
                    return StatusCode(403, new { message = "Você não tem permissão para apagar esta qualificação." });
                }

                _service.Delete(id);
                return Ok(new { message = "Qualificação apagada com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno no servidor: {ex.Message}" });
            }
        }

    }
}
