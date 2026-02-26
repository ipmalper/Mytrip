using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Domain.Exceptions;

namespace MyTrip.Domain.ValueObjects
{
    public class Address
    {
        public string Street { get; }
        public string City { get; }
        public string State { get; }
        public string PostalCode { get; }

        private Address() { }

        public Address(string street, string city, string state, string postalCode)
        {
            if (string.IsNullOrWhiteSpace(street))
                throw new DomainException("Street is required.");

            if (string.IsNullOrWhiteSpace(city))
                throw new DomainException("City is required.");

            if (string.IsNullOrWhiteSpace(state))
                throw new DomainException("State is required.");

            if (string.IsNullOrWhiteSpace(postalCode))
                throw new DomainException("Postal code is required.");

            Street = street;
            City = city;
            State = state;
            PostalCode = postalCode;
        }

        public override string ToString()
        {
            return $"{Street}, {City}, {State}, {PostalCode}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Address other)
                return false;

            return Street == other.Street &&
                   City == other.City &&
                   State == other.State &&
                   PostalCode == other.PostalCode;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Street, City, State, PostalCode);
        }
    }
}
