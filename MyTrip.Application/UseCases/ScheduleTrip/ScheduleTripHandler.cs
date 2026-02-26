using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        public async Task<Guid> HandleAsync(ScheduleTripCommand command)
        {
            // 1️⃣ Validar niño
            var child = await _childRepository.GetByIdAsync(command.ChildId);
            if (child == null || !child.IsActive)
                throw new DomainException("Child not found or inactive.");

            // 2️⃣ Validar duplicidad de viaje
            var existsTrip = await _tripRepository
                .ExistsForChildAtAsync(command.ChildId, command.ScheduledDateTime);

            if (existsTrip)
                throw new DomainException("Child already has a scheduled trip at this time.");

            // 3️⃣ Obtener conductor disponible
            var driver = await _driverRepository.GetAvailableDriverAsync();
            if (driver == null || !driver.CredentialsValid)
                throw new DomainException("No available driver.");

            // 4️⃣ Crear entidad Trip
            var trip = new Trip(
                child.Id,
                driver.Id,
                command.ScheduledDateTime
            );
        
            // 5️⃣ Persistir
            await _tripRepository.AddAsync(trip);

            await _auditRepository.AddAsync(
            new AuditLog(
                "TripScheduled",
                $"Trip {trip.Id} scheduled for child {trip.ChildId}"
    )
);
            // 6️⃣ Retornar resultado
            return trip.Id;
        }
    }
}
