using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using static MyTrip.Domain.Tests.Helpers.TestDataBuilders;

namespace MyTrip.Domain.Tests.Entities
{
    public class DriverTest
    {
        [Fact]
        public void DefaultDriver_Should_Be_Available_And_Valid()
        {
            var driver = DriverBuilder.Default();

            driver.CredentialsValid.Should().BeTrue();
            driver.IsAvailable.Should().BeTrue();
        }

        [Fact]
        public void WithInvalidCredentials_Should_Create_InvalidDriver()
        {
            var driver = DriverBuilder.WithInvalidCredentials();

            driver.CredentialsValid.Should().BeFalse();
            driver.IsAvailable.Should().BeTrue(); 
        }
    }
}
