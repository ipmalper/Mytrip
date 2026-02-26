using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using MyTrip.Domain.Entities;
using MyTrip.Domain.Exceptions;

namespace MyTrip.Domain.Tests
{
    public class TripTests
    {
        [Fact]
        public void ConfirmPickup_Should_ChangeStatusToCompleted_When_InProgress()
        {
            // Arrange
            var trip = new Trip(
                childId: Guid.NewGuid(),
                driverId: Guid.NewGuid(),
                scheduledDateTime: DateTime.UtcNow.AddHours(1)
            );
            trip.StartTrip(); // Poner en InProgress

            // Act
            trip.ConfirmPickup();

            // Assert
            trip.Status.Should().Be(TripStatus.Completed);
        }

        [Fact]
        public void ConfirmPickup_Should_Throw_When_NotInProgress()
        {
            // Arrange
            var trip = new Trip(
                childId: Guid.NewGuid(),
                driverId: Guid.NewGuid(),
                scheduledDateTime: DateTime.UtcNow.AddHours(1)
            );
            // No llamamos a StartTrip, se queda en Scheduled

            // Act
            Action act = () => trip.ConfirmPickup();

            // Assert
            act.Should()
               .Throw<DomainException>()
               .WithMessage("Pickup not allowed.");
        }

        // También puedes probar otros comportamientos, por ejemplo:
        [Fact]
        public void StartTrip_Should_ChangeStatusToInProgress_When_Scheduled()
        {
            // Arrange
            var trip = new Trip(
                childId: Guid.NewGuid(),
                driverId: Guid.NewGuid(),
                scheduledDateTime: DateTime.UtcNow.AddHours(1)
            );

            // Act
            trip.StartTrip();

            // Assert
            trip.Status.Should().Be(TripStatus.InProgress);
        }

        [Fact]
        public void Cancel_Should_ChangeStatusToCancelled_When_NotCompleted()
        {
            // Arrange
            var trip = new Trip(
                childId: Guid.NewGuid(),
                driverId: Guid.NewGuid(),
                scheduledDateTime: DateTime.UtcNow.AddHours(1)
            );
            trip.StartTrip(); // opcional

            // Act
            trip.Cancel();

            // Assert
            trip.Status.Should().Be(TripStatus.Cancelled);
        }
    }
}

