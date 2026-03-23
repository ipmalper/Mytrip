using System.Data;
using Dapper;
using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Domain.Entities;
using MyTrip.Infrastructure.Persistence;

namespace MyTrip.Infrastructure.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly DapperContext _context;

        public AuditLogRepository(DapperContext context)
        {
            _context = context;
        }
        public async Task AddAsync(AuditLog log)
        {
            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(
                "sp_AuditLogs_Insert",
                new
                {
                    log.Id,
                    log.EventType,
                    log.Description,
                    log.CreatedAt
                },
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<AuditLog>> GetPagesAsync(int pageSize, DateTime? lastCreatedAt)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<AuditLog>(
                "sp_AuditLogs_GetPaged",
                new { pageSize, lastCreatedAt },
                commandType: CommandType.StoredProcedure);
        }
    }
}
