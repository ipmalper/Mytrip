using FluentAssertions;
using MyTrip.Domain.Entities;
using MyTrip.Domain.ValueObjects;

namespace MyTrip.Domain.Tests.Helpers
{
    public class TestDataBuilders
    {
        public static class TripBuilder
        {
            public static Trip Scheduled() => new Trip(
            childId: Guid.NewGuid(),
            driverId: Guid.NewGuid(),
            scheduledDateTime: DateTime.UtcNow.AddHours(1)
        );

            public static Trip InProgress()
            {
                var trip = Scheduled();
                trip.StartTrip();
                return trip;
            }
        }
        public static class ChildBuilder
        {
            public static Child Active() => new Child(
                parentId: Guid.NewGuid(),
                fullName: "Juan Pérez López",
                pickupAddress: new Address("Calle 5", "Colonia Centro", "Puebla", "72000")
            );

            public static Child Inactive()
            {
                var child = Active();
                child.Deactivate();
                return child;
            }
        }

        public static class AuditLogBuilder
        {
            // Builder básico con valores por defecto
            public static AuditLog Default() => new AuditLog(
                eventType: "TripCreated",
                description: "Trip was created"
            );

            // Variantes para diferentes escenarios de prueba
            public static AuditLog TripStarted() => new AuditLog(
                eventType: "TripStarted",
                description: "Driver started the trip"
            );

            public static AuditLog TripCompleted() => new AuditLog(
                eventType: "TripCompleted",
                description: "Trip was completed successfully"
            );

            public static AuditLog ChildRegistered() => new AuditLog(
                eventType: "ChildRegistered",
                description: "New child registered in the system"
            );

            public static AuditLog DriverCredentialsInvalidated() => new AuditLog(
                eventType: "CredentialsInvalidated",
                description: "Driver credentials were invalidated"
            );

            // Builder con descripción larga para pruebas de borde
            public static AuditLog WithLongDescription() => new AuditLog(
                eventType: "SystemError",
                description: new string('A', 500) // Descripción de 500 caracteres
            );
        }

        public static class DriverBuilder
        {
            public static Driver Default() => new Driver(
                userId: Guid.NewGuid(),
                vehicleId: Guid.NewGuid(),
                licenseNumber: "LIC-12345"
            ); 

            public static Driver WithInvalidCredentials()
            {
                var driver = Default();
                driver.InvalidateCredentials();
                return driver;
            }
            public static Driver Unavailable()
            {
                var driver = Default();
                driver.SetAvailability(false);
                return driver;
            }

        }
    }
}
