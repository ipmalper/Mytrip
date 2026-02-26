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

        public async Task<ErrorOr<Success>> HandleAsync(ConfirmPickupCommand command)
        {
            var trip = await _tripRepository.GetByIdAsync(command.TripId);
            if (trip == null)
                return Errors.ConfirmPickup.TripNotFound;

            try
            {
                trip.StartTrip();
                trip.ConfirmPickup();
            }
            catch (DomainException ex)
            {
                // Mapear la excepción a un error según el mensaje o tipo
                if (ex.Message.Contains("cannot be started"))
                    return Errors.Trip.TripCannotBeStarted;
                if (ex.Message.Contains("Pickup not allowed"))
                    return Errors.Trip.PickupNotAllowed;
                // Por defecto
                return Error.Failure("Trip.Unexpected", ex.Message);
            }

            await _tripRepository.UpdateAsync(trip);
            await _auditRepository.AddAsync(new AuditLog("PickupConfirmed", $"Trip {trip.Id} pickup confirmed"));

            return new Success(); // o Result.Success() si definimos un tipo
        }
    }
}
