using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace MyTrip.Application.UseCases.ConfirmPickup
{
    public class ConfirmPickupCommandValidator : AbstractValidator<ConfirmPickupCommand>
    {
        public ConfirmPickupCommandValidator()
        {
            RuleFor(x => x.TripId)
                .NotEmpty()
                .WithMessage("El identificador del viaje es obligatorio.")
                .Must(id => id != Guid.Empty)
                .WithMessage("El identificador del viaje no puede ser vacío.");
        }
    }
}
