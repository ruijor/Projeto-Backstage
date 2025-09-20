using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _userService.GetAllUsers();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, UserPostPut user)
        {
            try
            {
                // Obter o ID do user autenticado do token JWT
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
                if (userIdClaim == null)
                {
                    return Unauthorized("Token inválido ou não encontrado.");
                }

                if (!int.TryParse(userIdClaim.Value, out var authenticatedUserId))
                {
                    return Unauthorized("Token inválido.");
                }

                // Verificar se o ID do user autenticado corresponde ao ID solicitado
                if (authenticatedUserId != id)
                {
                    return Unauthorized("Você não tem permissão para atualizar este user.");
                }

                var existingUser = _userService.GetUserById(id);
                if (existingUser == null)
                {
                    return NotFound("User não encontrado.");
                }

                _userService.UpdateUser(id, user);
                return NoContent();
            }
            catch (Exception ex)
            {
                // Retornar um erro genérico caso algo inesperado aconteça
                return StatusCode(500, $"Erro interno no servidor: {ex.Message}");
            }
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                // Obter o ID do user autenticado do token JWT
                var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
                if (userIdClaim == null)
                {
                    return Unauthorized("Token inválido ou não encontrado.");
                }

                if (!int.TryParse(userIdClaim.Value, out var authenticatedUserId))
                {
                    return Unauthorized("Token inválido.");
                }

                // Verificar se o ID do user autenticado corresponde ao ID solicitado
                if (authenticatedUserId != id)
                {
                    return Unauthorized("Você não tem permissão para apagar este user.");
                }

                var existingUser = _userService.GetUserById(id);
                if (existingUser == null)
                {
                    return NotFound("User não encontrado.");
                }

                _userService.DeleteUser(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                // Retornar um erro genérico caso algo inesperado aconteça
                return StatusCode(500, $"Erro interno no servidor: {ex.Message}");
            }
        }

    }
}
