using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SkillController : ControllerBase
    {
        private readonly SkillService _skillService;

        public SkillController(SkillService skillService)
        {
            _skillService = skillService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var skills = _skillService.GetAllSkills();
            return Ok(skills);
        }

        [HttpGet("user/{userId}")]
        public IActionResult GetByUserId(int userId)
        {
            var skills = _skillService.GetSkillsByUserId(userId);
            return Ok(skills);
        }

        [HttpPost]
        public IActionResult Add([FromBody] SkillPostPut skill)
        {
            try
            {
                // Obter o ID do usuário autenticado do token JWT
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int loggedUserId))
                {
                    return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
                }

                // Verificar se o userId da skill corresponde ao usuário autenticado
                if (skill.UserId != loggedUserId)
                {
                    return StatusCode(403, new { message = "Você não tem permissão para adicionar essa skill." });
                }

                if (!ModelState.IsValid) return BadRequest(ModelState);

                _skillService.AddSkill(skill);
                return Ok(new { message = "Skill adicionada com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno no servidor: {ex.Message}" });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] SkillPostPut skill)
        {
            try
            {
                // Obter o ID do usuário autenticado do token JWT
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int loggedUserId))
                {
                    return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
                }

                // Verificar se a skill existe e pertence ao usuário autenticado
                var existingSkill = _skillService.GetAllSkills().FirstOrDefault(s => s.Id == id);
                if (existingSkill == null)
                {
                    return NotFound(new { message = "Skill não encontrada." });
                }

                if (existingSkill.UserId != loggedUserId)
                {
                    return StatusCode(403, new { message = "Você não tem permissão para atualizar essa skill." });
                }

                _skillService.UpdateSkill(id, skill);
                return Ok(new { message = "Skill atualizada com sucesso!" });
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
                    return Unauthorized(new { message = "Usuário não autenticado ou token inválido." });
                }

                // Verificar se a skill existe e pertence ao usuário autenticado
                var existingSkill = _skillService.GetAllSkills().FirstOrDefault(s => s.Id == id);
                if (existingSkill == null)
                {
                    return NotFound(new { message = "Skill não encontrada." });
                }

                if (existingSkill.UserId != loggedUserId)
                {
                    return StatusCode(403, new { message = "Você não tem permissão para apagar essa skill." });
                }

                _skillService.DeleteSkill(id);
                return Ok(new { message = "Skill apagada com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Erro interno no servidor: {ex.Message}" });
            }
        }

    }
}
