using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ErrorOr;
using MyTrip.Application.Common.Errors;
using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Domain.Entities;
using MyTrip.Domain.Exceptions;

namespace MyTrip.Application.UseCases.ScheduleTrip
{
    public class ScheduleTripHandler
    {
        private readonly ITripRepository _tripRepository;
        private readonly IChildRepository _childRepository;
        private readonly IDriverRepository _driverRepository;
        private readonly IAuditLogRepository _auditRepository;

        public ScheduleTripHandler(
            ITripRepository tripRepository,
            IChildRepository childRepository,
            IDriverRepository driverRepository,
            IAuditLogRepository auditLogRepository)
        {
            _tripRepository = tripRepository;
            _childRepository = childRepository;
            _driverRepository = driverRepository;
            _auditRepository = auditLogRepository;
        }

        public async Task<ErrorOr<Guid>> HandleAsync(ScheduleTripCommand command)
        {
            // 1️⃣ Validar niño
            var child = await _childRepository.GetByIdAsync(command.ChildId);
            if (child == null)
                return Errors.Trip.ChildNotFound;

            if (!child.IsActive)
                return Errors.Trip.ChildInactive;

            // 2. Validar duplicidad de viaje
            var existsTrip = await _tripRepository
                .ExistsForChildAtAsync(command.ChildId, command.ScheduledDateTime);

            if (existsTrip)
                return Errors.Trip.DuplicateTrip;

            // 3. Obtener conductor disponible
            var driver = await _driverRepository.GetAvailableDriverAsync();
            if (driver == null || !driver.CredentialsValid)
                return Errors.Trip.NoDriverAvailable;

            // 4. Crear entidad Trip (asumiendo que el constructor acepta estos parámetros)
            var trip = new Trip(
                child.Id,
                driver.Id,
                command.ScheduledDateTime
            );

            // 5. Persistir
            await _tripRepository.AddAsync(trip);

            // 6. Auditoría
            await _auditRepository.AddAsync(
                new AuditLog(
                    "TripScheduled",
                    $"Trip {trip.Id} scheduled for child {trip.ChildId}"
                )
            );

            // 7. Retornar el ID del viaje (éxito)
            return trip.Id;
        }
    }
}
