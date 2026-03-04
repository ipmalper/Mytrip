 using System;
using Dapper;
using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Domain.Entities;
using MyTrip.Infrastructure.Persistence;
using MyTrip.Domain.Enums;

namespace MyTrip.Infrastructure.Repositories
{
    public class TripRepository : ITripRepository
    {
        private readonly DapperContext _context;

        public TripRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Trip trip)
        {
            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(
                "sp_Trips_Insert",
                new
                {
                    trip.Id,
                    trip.ChildId,
                    trip.DriverId,
                    trip.ScheduledDateTime,
                    Status = trip.Status.ToString(),
                    trip.CreatedAt
                },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<bool> ExistsForChildAtAsync(Guid childId, DateTime dateTime)
        {
            using var connection = _context.CreateConnection();

            var count = await connection.ExecuteScalarAsync<int>(
                "sp_Trips_ExistsForChildAt",
                new { ChildId = childId, ScheduledDateTime = dateTime },
                commandType: System.Data.CommandType.StoredProcedure);

            return count > 0;
        }

        public async Task<Trip?> GetByIdAsync(Guid tripId)
        {
            using var connection = _context.CreateConnection();

            var result = await connection.QuerySingleOrDefaultAsync<dynamic>(
                "sp_Trips_GetById",
                new { Id = tripId },
                commandType: System.Data.CommandType.StoredProcedure);

            if (result == null)
                return null;

            // Convierte Status de string a enum
            if (!TripStatus.TryFromName(result.Status, out TripStatus status))
                throw new Exception($"Invalid status value from DB: {result.Status}");

            return Trip.ReconstruirDesdeBD(
                id: result.Id,
                childId: result.ChildId,
                driverId: result.DriverId,
                scheduledDateTime: result.ScheduledDateTime,
                status: status,
                createdAt: result.CreatedAt
            );
        }

        public async Task UpdateAsync(Trip trip)
        {
            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(
                "sp_Trips_UpdateStatus",
                new
                {
                    Id = trip.Id,
                    Status = trip.Status.ToString()  // Convierte enum a string para el SP
                },
                commandType: System.Data.CommandType.StoredProcedure
            );
        }
    }
}
