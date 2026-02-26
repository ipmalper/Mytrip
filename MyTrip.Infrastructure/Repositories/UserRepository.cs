using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Domain.Entities;
using MyTrip.Domain.Enums;
using MyTrip.Infrastructure.Persistence;

namespace MyTrip.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private class UserDbModel
        {
            public Guid Id { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public string PasswordHash { get; set; }
            public string Role { get; set; }
            public bool IsActive { get; set; }
            public DateTime CreatedAt { get; set; }
        }
        private readonly DapperContext _context;

        public UserRepository(DapperContext context)
        {
            _context = context;
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QuerySingleOrDefaultAsync<UserDbModel>(
                "sp_Users_GetByEmail",
                new { Email = email },
                commandType: System.Data.CommandType.StoredProcedure);

            if (result == null)
                return null;

            if (!Enum.TryParse<UserRole>(result.Role, true, out var role))
                throw new Exception($"Rol inválido en base de datos: {result.Role}");

            return User.ReconstruirDesdeBD(
                id: result.Id,
                fullName: result.FullName,
                email: result.Email,
                passwordHash: result.PasswordHash,
                role: role,
                isActive: result.IsActive,
                createdAt: result.CreatedAt
            );
        }
    }
}
