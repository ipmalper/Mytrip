using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace MyTrip.Application.UseCases.ScheduleTrip
{
    public class ScheduleTripValidator : AbstractValidator<ScheduleTripCommand>
    {
        public ScheduleTripValidator()
        {
            RuleFor(x => x.ParentId).NotEmpty();
            RuleFor(x => x.ChildId).NotEmpty();
            RuleFor(x => x.ScheduledDateTime)
                .GreaterThan(DateTime.UtcNow);
        }
    }
}
