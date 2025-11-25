using Microsoft.AspNetCore.Mvc;
using College_Voting_Portal.DTOs;
using College_Voting_Portal.ServiceInterface;

namespace College_Voting_Portal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] LoginDto loginDto)
        {
            var user = await _authService.LoginAsync(loginDto);
            if (user == null)
                return Unauthorized("Invalid credentials");

            var token = _authService.GenerateJwtToken(user);
            return Ok(new { User = user, Token = token });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] CompleteRegistrationDto registrationDto)
        {
            try
            {
                var user = await _authService.RegisterAsync(registrationDto);
                var token = _authService.GenerateJwtToken(user);
                return Ok(new { User = user, Token = token });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }




    }

}