using FluentAssertions;
using MyTrip.Domain.Entities;
using MyTrip.Domain.ValueObjects;
using static MyTrip.Domain.Tests.Helpers.TestDataBuilders;

namespace MyTrip.Domain.Tests.Entities
{
    public class ChildTests
    {
        [Fact]
        public void NewChild_Should_Start_With_IsActive_True()
        {
            var child = ChildBuilder.Active();
            child.IsActive.Should().BeTrue();
        }

        [Fact]
        public void Constructor_Should_Throw_ArgumentNullException_When_FullName_Is_Null()
        {
            var act = () => new Child(
                parentId: Guid.NewGuid(),
                fullName: null!,
                pickupAddress: new Address("Calle 5", "Colonia Centro", "Puebla", "72000")
            );

            act.Should().Throw<ArgumentNullException>()
               .WithParameterName("fullName");
        }

        [Fact]
        public void Constructor_Should_Throw_ArgumentNullException_When_PickupAddress_Is_Null()
        {
            var act = () => new Child(
                parentId: Guid.NewGuid(),
                fullName: "Juan Pérez López",
                pickupAddress: null!
            );

            act.Should().Throw<ArgumentNullException>()
               .WithParameterName("pickupAddress");
        }

        [Fact]
        public void Deactivate_Should_Change_IsActive_To_False()
        {
            var child = ChildBuilder.Active();
            child.Deactivate();
            child.IsActive.Should().BeFalse();
        }

        [Fact]
        public void Reconstruct_Should_Allow_Inactive_Child_From_Database()
        {
            var child = Child.Reconstruct(
                id: Guid.NewGuid(),
                parentId: Guid.NewGuid(),
                fullName: "Juan Pérez López",
                pickupAddress: new Address("Calle 5", "Colonia Centro", "Puebla", "72000"),
                isActive: false
            );

            child.IsActive.Should().BeFalse();
        }
    }
}
