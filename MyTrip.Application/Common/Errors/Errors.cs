using ErrorOr;
namespace MyTrip.Application.Common.Errors
{
    public static class Errors
    {
        public static class Authentication
        {
            public static Error InvalidCredentials => Error.Unauthorized(
                 code: "Auth.InvalidCredentials",
                 description: "Credenciales inválidas.");
        }
        public static class Trip
        {
            public static Error ChildNotFound => Error.NotFound(
                code: "Trip.ChildNotFound",
                description: "The specified child was not found.");

            public static Error ChildInactive => Error.Validation(
                code: "Trip.ChildInactive",
                description: "The child is inactive and cannot schedule trips.");

            public static Error DuplicateTrip => Error.Conflict(
                code: "Trip.Duplicate",
                description: "The child already has a scheduled trip at this time.");

            public static Error NoDriverAvailable => Error.Failure(
                code: "Trip.NoDriverAvailable",
                description: "No available driver at this time.");
            public static Error TripNotFound => Error.NotFound(
                code: "Trip.NotFound",
                description: "The specified trip was not found.");

            public static Error TripCannotBeStarted => Error.Failure(
                code: "Trip.CannotStart",
                description: "The trip cannot be started because it is not in Scheduled state.");

            public static Error PickupNotAllowed => Error.Conflict(
                code: "Trip.PickupNotAllowed",
                description: "Pickup confirmation is not allowed at this stage.");
        }
        public static class ConfirmPickup
        {
            public static Error TripNotFound => Error.NotFound(
                code: "ConfirmPickup.TripNotFound",
                description: "The specified trip was not found.");

            public static Error InvalidState => Error.Validation(
                code: "ConfirmPickup.InvalidState",
                description: "Trip cannot be confirmed in its current state.");

            public static Error AlreadyConfirmed => Error.Conflict(
                code: "ConfirmPickup.AlreadyConfirmed",
                description: "Trip has already been confirmed.");
        }

    }
}
