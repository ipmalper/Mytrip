using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyTrip.Application.UseCases.Auth;

namespace MyTrip.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly LoginHandler _handler;

        public AuthController(LoginHandler handler)
        {
            _handler = handler;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var token = await _handler.HandleAsync(command);
            return Ok(new { token });
        }
    }
}
