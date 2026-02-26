using Dapper;
using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Domain.Entities;
using MyTrip.Infrastructure.Mappings;
using MyTrip.Infrastructure.Persistence;

namespace MyTrip.Infrastructure.Repositories
{
    public class ChildRepository : IChildRepository
    {
        private readonly DapperContext _context;

        public ChildRepository(DapperContext context)
        {
            _context = context;
        }
        public async Task<Child?> GetByIdAsync(Guid childId)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QuerySingleOrDefaultAsync<dynamic>(
                "sp_Children_GetById",
                new { Id = childId },
                commandType: System.Data.CommandType.StoredProcedure);

            if (result == null)
                return null;

            var address = AddressMapper.ToDomain(
                result.PickupStreet,
                result.PickupCity,
                result.PickupState,
                result.PickupPostalCode
            );

            return Child.Reconstruct(
        id: result.Id,           // ← El Id que viene de la base de datos
        parentId: result.ParentId,
        fullName: result.FullName,
        pickupAddress: address,
        isActive: result.IsActive   // Asegúrate que el SP devuelva IsActive
    );
        }
    }
}
