using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Domain.Entities;

namespace MyTrip.Application.Interfaces.Repositories
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog log);
        Task<IEnumerable<AuditLog>> GetPagesAsync(int pageSize, DateTime? lastCreatedAt);
    }
}
