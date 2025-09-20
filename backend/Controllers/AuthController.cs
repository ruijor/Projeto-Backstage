using backend.Services;
using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly UserService _userService;

        public AuthController(JwtTokenGenerator jwtTokenGenerator, UserService userService)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
            _userService = userService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest loginRequest)
        {
            var user = _userService.AuthenticateUser(loginRequest.Username, loginRequest.Password);
            if (user != null)
            {
                var token = _jwtTokenGenerator.GenerateToken(user.ID.ToString());
                return Ok(new { Token = token });
            }

            return Unauthorized(new { message = "Dados inválidos." });
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Register model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _userService.RegisterUser(model);
                return Ok(new { message = "Utilizador criado com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }


        [HttpGet("username/{username}")]
        public IActionResult GetByUsername(string username)
        {
            var user = _userService.GetUserByUsername(username);
            if (user == null) return NotFound();
            return Ok(user);
        }

    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    
}
