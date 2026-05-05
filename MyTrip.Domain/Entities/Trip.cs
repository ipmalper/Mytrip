using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Domain.Enums;
using MyTrip.Domain.Exceptions;

namespace MyTrip.Domain.Entities
{ 
    public class Trip
    {
        public Guid Id { get; private set; }
        public Guid ChildId { get; private set; }
        public Guid DriverId { get; private set; }
        public DateTime ScheduledDateTime { get; private set; }
        public TripStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private Trip() { }

        public Trip(Guid childId, Guid driverId, DateTime scheduledDateTime)
        {
            Id = Guid.NewGuid();
            ChildId = childId;
            DriverId = driverId;
            ScheduledDateTime = scheduledDateTime;
            Status = TripStatus.Scheduled;
            CreatedAt = DateTime.UtcNow;
        }
        public static Trip ReconstruirDesdeBD(
            Guid id,
            Guid childId,
            Guid driverId,
            DateTime scheduledDateTime,
            TripStatus status,
            DateTime createdAt)
        {
            return new Trip
            {
                Id = id,
                ChildId = childId,
                DriverId = driverId,
                ScheduledDateTime = scheduledDateTime,
                Status = status,
                CreatedAt = createdAt
            };
        }

        public void StartTrip()
        {
            if (Status != TripStatus.Scheduled)
                throw new DomainException("Trip cannot be started.");

            Status = TripStatus.InProgress;
        }

        public void ConfirmPickup()
        {
            if (Status != TripStatus.InProgress)
                throw new DomainException("Pickup not allowed.");

            Status = TripStatus.Completed;
        }

        public void Cancel()
        {
            if (Status == TripStatus.Completed)
                throw new DomainException("Completed trip cannot be cancelled.");

            Status = TripStatus.Cancelled;
        }
    }
}
