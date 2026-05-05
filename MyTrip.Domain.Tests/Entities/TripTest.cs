using FluentAssertions;
using MyTrip.Domain.Entities;
using MyTrip.Domain.Exceptions;
using static MyTrip.Domain.Tests.Helpers.TestDataBuilders;

namespace MyTrip.Domain.Tests.Entities
{
    public class TripTest
    {
        [Fact]
        public void NewTrip_Should_Start_With_Scheduled_Status()
        {
            var trip = TripBuilder.Scheduled();
            trip.Status.Should().Be(TripStatus.Scheduled);
        }   
        [Fact]
        public void ConfirmPickup_Should_ChangeStatusToCompleted_When_InProgress()
        {
            var trip = TripBuilder.InProgress();
            trip.ConfirmPickup();
            trip.Status.Should().Be(TripStatus.Completed);
        }

        [Fact]
        public void ConfirmPickup_Should_Throw_DomainException_When_NotInProgress()
        {
            var trip = TripBuilder.Scheduled();   
            var act = () => trip.ConfirmPickup();
            act.Should().Throw<DomainException>()
               .WithMessage("Pickup not allowed.");
        }

        [Fact]
        public void StartTrip_Should_ChangeStatusToInProgress_When_Scheduled()
        {
            var trip = TripBuilder.Scheduled();   
            trip.StartTrip();
            trip.Status.Should().Be(TripStatus.InProgress);
        }

        [Fact]
        public void Cancel_Should_ChangeStatusToCancelled_When_NotCompleted()
        {
            var trip = TripBuilder.Scheduled();  
            trip.Cancel();
            trip.Status.Should().Be(TripStatus.Cancelled);
        }
    }
}
