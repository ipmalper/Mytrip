using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Application.Interfaces.Repositories;
using MyTrip.Domain.Entities;
using MyTrip.Domain.Exceptions;

namespace MyTrip.Application.UseCases.ConfirmPickup
{
    public class ConfirmPickupHandler
    {
        private readonly ITripRepository _tripRepository;
        private readonly IAuditLogRepository _auditRepository;

        public ConfirmPickupHandler(ITripRepository tripRepository, IAuditLogRepository auditLogRepository)
        {
            _tripRepository = tripRepository;
            _auditRepository = auditLogRepository;
        }

        public async Task HandleAsync(ConfirmPickupCommand command)
        {
            var trip = await _tripRepository.GetByIdAsync(command.TripId);

            if (trip == null)
                throw new DomainException("Trip not found.");

            trip.StartTrip();
            trip.ConfirmPickup();

            await _tripRepository.UpdateAsync(trip);

            await _auditRepository.AddAsync(
            new AuditLog(
                "PickupConfirmed",
                $"Trip {trip.Id} pickup confirmed"
    )
);
        }
    }
}
