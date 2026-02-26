using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Domain.ValueObjects;

namespace MyTrip.Infrastructure.Mappings
{
    public class AddressMapper
    {
        public static Address ToDomain(
        string street,
        string city,
        string state,
        string postalCode)
        {
            return new Address(street, city, state, postalCode);
        }
    }
}
