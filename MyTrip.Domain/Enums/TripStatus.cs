using Ardalis.SmartEnum;

namespace MyTrip.Domain.Enums
{
    public abstract class TripStatus : SmartEnum<TripStatus>
    {
        public static readonly TripStatus Scheduled = new ScheduledStatus();
        public static readonly TripStatus InProgress = new InProgressStatus();
        public static readonly TripStatus Completed = new CompletedStatus();
        public static readonly TripStatus Cancelled = new CancelledType();
        protected TripStatus(string name, int value) : base(name, value) { }

        // El "contrato" mágico: cada estado debe saber a qué estado puede avanzar
        public abstract bool CanTransitionTo(TripStatus nextStatus);
        
        private sealed class ScheduledStatus : TripStatus
        {
            public ScheduledStatus() : base("Scheduled", 1) { }
            // De Programado SOLO puedes pasar a En Curso
            public override bool CanTransitionTo(TripStatus next) => next == TripStatus.InProgress;
        }

        private sealed class InProgressStatus : TripStatus
        {
            public InProgressStatus() : base("InProgress", 2) { }
            // De En Curso SOLO puedes pasar a Completado
            public override bool CanTransitionTo(TripStatus next) => next == TripStatus.Completed;
        }

        private sealed class CompletedStatus : TripStatus
        {
            public CompletedStatus() : base("Completed", 3) { }
            // Si ya se completó, no puede cambiar a nada más
            public override bool CanTransitionTo(TripStatus next) => false;
        }
        private sealed class CancelledType : TripStatus
        {
            public CancelledType() : base("Cancelled", 4) { }
            public override bool CanTransitionTo(TripStatus next) => false;
        }
    }
}
