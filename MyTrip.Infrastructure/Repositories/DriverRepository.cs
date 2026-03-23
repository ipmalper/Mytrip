using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Domain.Entities;
using MyTrip.Infrastructure.Persistence;

namespace MyTrip.Infrastructure.Repositories
{
    public class DriverRepository : IDriverRepository
    {
        private readonly DapperContext _context;

        public DriverRepository(DapperContext context)
        {
            _context = context;
        }
        public async Task<Driver?> GetAvailableDriverAsync()
        {
            using var connection = _context.CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<Driver>(
                "sp_Drivers_GetAvailable",
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<Driver?> GetByUserIdAsync(Guid userId)
        {
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Driver>(
                "SELECT * FROM Drivers WHERE UserId = @UserId",
                new { UserId = userId });
        }
    }
}
