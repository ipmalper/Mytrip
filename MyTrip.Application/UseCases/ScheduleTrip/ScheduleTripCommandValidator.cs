using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace MyTrip.Application.UseCases.ScheduleTrip
{
    public class ScheduleTripCommandValidator : AbstractValidator<ScheduleTripCommand>
    {

        public ScheduleTripCommandValidator()
        {
            // ParentId
            RuleFor(x => x.ParentId)
                .NotEmpty()
                .WithMessage("El identificador del padre es obligatorio.")
                .Must(id => id != Guid.Empty)
                .WithMessage("El identificador del padre no puede ser vacío.");

            // ChildId
            RuleFor(x => x.ChildId)
                .NotEmpty()
                .WithMessage("El identificador del niño es obligatorio.")
                .Must(id => id != Guid.Empty)
                .WithMessage("El identificador del niño no puede ser vacío.");

            // Fecha programada
            RuleFor(x => x.ScheduledDateTime)
                .NotEmpty()
                .WithMessage("La fecha del viaje es obligatoria.")
                .Must(date => date > DateTime.UtcNow)
                .WithMessage("La fecha del viaje no puede estar en el pasado.");

            // Dirección
            RuleFor(x => x.PickupAddress)
                .NotNull()
                .WithMessage("La dirección de recogida es obligatoria.");
        }
    }
}
