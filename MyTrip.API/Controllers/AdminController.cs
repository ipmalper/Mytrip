using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyTrip.Application.Interfaces.Repositories;

namespace MyTrip.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAuditLogRepository _auditRepository;

        public AdminController(IAuditLogRepository auditRepository)
        {
            _auditRepository = auditRepository;
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("audit-logs")]
        public async Task<IActionResult> GetLogs(int pageSize = 20, DateTime? lastCreatedAt = null)
        {
            var logs = await _auditRepository.GetPagesAsync(pageSize, lastCreatedAt);

            var nextCursor = logs.Any() ? logs.Last().CreatedAt : (DateTime?)null;
            return Ok(new { logs, nextCursor });
        }
    }
}
