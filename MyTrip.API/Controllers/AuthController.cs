using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyTrip.Application.UseCases.Auth;
using ErrorOr;
using MyTrip.API.Controllers.Base;

namespace MyTrip.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ApiControllerBase
    {
        private readonly LoginHandler _handler;

        public AuthController(LoginHandler handler)
        {
            _handler = handler;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginCommand command)
        {
            var result = await _handler.HandleAsync(command);

            if (result.IsError)
                return HandleFailure(result);

            // Éxito
            return Ok(new { token = result.Value });
        }
    }
}
