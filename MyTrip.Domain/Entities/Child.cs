using MyTrip.Domain.ValueObjects;

namespace MyTrip.Domain.Entities
{
    public class Child
    {
        public Guid Id { get; private set; }
        public Guid ParentId { get; private set; }
        public string FullName { get; private set; }
        public Address PickupAddress { get; private set; }
        public bool IsActive { get; private set; }

        // Constructor privado (para que nadie lo use directamente)
        private Child() { }

        // Constructor para CREAR niños NUEVOS
        public Child(Guid parentId, string fullName, Address pickupAddress)
        {
            Id = Guid.NewGuid();                    // Solo aquí se genera nuevo Id
            ParentId = parentId;
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
            PickupAddress = pickupAddress ?? throw new ArgumentNullException(nameof(pickupAddress));
            IsActive = true;
        }

        // Método especial para cuando viene de la BASE DE DATOS
        // (lo hacemos internal o public según donde esté el repositorio)
        public static Child Reconstruct(
            Guid id,
            Guid parentId,
            string fullName,
            Address pickupAddress,
            bool isActive)
        {
            return new Child
            {
                Id = id,                           // ← Usamos el Id real de la BD
                ParentId = parentId,
                FullName = fullName ?? throw new ArgumentNullException(nameof(fullName)),
                PickupAddress = pickupAddress ?? throw new ArgumentNullException(nameof(pickupAddress)),
                IsActive = isActive
            };
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
