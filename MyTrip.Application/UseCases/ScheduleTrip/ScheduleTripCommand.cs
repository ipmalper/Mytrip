using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Domain.ValueObjects;

namespace MyTrip.Application.UseCases.ScheduleTrip
{
    public record ScheduleTripCommand(
    Guid ParentId,
    Guid ChildId,
    DateTime ScheduledDateTime,
    Address PickupAddress
);
}
