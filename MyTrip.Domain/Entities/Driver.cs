using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTrip.Domain.Entities
{
    public class Driver
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public Guid VehicleId { get; private set; }
        public string LicenseNumber { get; private set; }
        public bool CredentialsValid { get; private set; }
        public bool IsAvailable { get; private set; }

        private Driver() { }

        public Driver(Guid userId, Guid vehicleId, string licenseNumber)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            VehicleId = vehicleId;
            LicenseNumber = licenseNumber;
            CredentialsValid = true;
            IsAvailable = true;
        }

        public void SetAvailability(bool available)
        {
            IsAvailable = available;
        }

        public void InvalidateCredentials()
        {
            CredentialsValid = false;
        }
    }
}
