using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using MyTrip.Domain.Entities;
using static MyTrip.Domain.Tests.Helpers.TestDataBuilders;

namespace MyTrip.Domain.Tests.Entities
{
    public class AuditLogTest
    {
        [Fact]
        public void NewAuditLog_Should_Initialize_With_Correct_Values()
        {
            var eventType = "UserLogin";
            var description = "User logged into the system";

            var auditLog = new AuditLog(eventType, description);

            auditLog.Id.Should().NotBeEmpty();
            auditLog.EventType.Should().Be(eventType);
            auditLog.Description.Should().Be(description);
            auditLog.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }
        [Fact]
        public void DefaultBuilder_Should_Create_Valid_AuditLog()
        {
            var auditLog = AuditLogBuilder.Default();

            auditLog.EventType.Should().Be("TripCreated");
            auditLog.Description.Should().Be("Trip was created");
            auditLog.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void TripCompleted_Should_Create_AuditLog_With_Correct_Values()
        {
            var auditLog = AuditLogBuilder.TripCompleted();

            auditLog.EventType.Should().Be("TripCompleted");
            auditLog.Description.Should().Be("Trip was completed successfully");
        }

        [Fact]
        public void AuditLog_Should_Accept_Empty_Strings()
        {
            var auditLog = new AuditLog("", "");

            auditLog.EventType.Should().BeEmpty();
            auditLog.Description.Should().BeEmpty();
        }

        [Fact]
        public void AuditLog_Should_Accept_Special_Characters()
        {
            var eventType = "Trip@#$%";
            var description = "Descripción con acentos y ñ";

            var auditLog = new AuditLog(eventType, description);

            auditLog.EventType.Should().Be(eventType);
            auditLog.Description.Should().Be(description);
        }

        [Fact]
        public void CreatedAt_Should_Be_Utc()
        {
            var auditLog = AuditLogBuilder.Default();

            // Verifica que la hora sea UTC (no tiene offset)
            auditLog.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
        }

        
    }
}
