using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Domain.Enums;

namespace MyTrip.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public UserRole Role { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private User() { }

        public User(string fullName, string email, string passwordHash, UserRole role)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.", nameof(email));
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash is required.", nameof(passwordHash));

            Id = Guid.NewGuid();
            FullName = fullName;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
        // Método para reconstruir desde BD (usa el constructor privado)
        public static User ReconstruirDesdeBD(
            Guid id,
            string fullName,
            string email,
            string passwordHash,
            UserRole role,
            bool isActive,
            DateTime createdAt)
        {
            return new User
            {
                Id = id,
                FullName = fullName,
                Email = email,
                PasswordHash = passwordHash,
                Role = role,
                IsActive = isActive,
                CreatedAt = createdAt
            };
        }
        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
