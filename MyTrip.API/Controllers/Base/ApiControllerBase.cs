using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ErrorOr;

namespace MyTrip.API.Controllers.Base
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiControllerBase : ControllerBase
    {
        /// <summary>
        /// Mapea un resultado de ErrorOr a una respuesta HTTP estándar.
        /// Usa esto en tus actions cuando el handler retorne ErrorOr.
        /// </summary>
        protected IActionResult HandleFailure<T>(ErrorOr<T>result)
        {
            if(!result.IsError)
            {
                return StatusCode(500, "Unexpected success in failure handler.");
            }
            var firstError = result.FirstError;

            return firstError.Type switch
            {
                ErrorType.Unauthorized => Unauthorized(new { error = firstError.Description }),
                ErrorType.Validation => BadRequest(new { error = firstError.Description }),
                ErrorType.NotFound => NotFound(new { error = firstError.Description }),
                ErrorType.Conflict => Conflict(new { error = firstError.Description }),
                _ => StatusCode(500, new { error = firstError.Description })
            };
        }
    }
}
