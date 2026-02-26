using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTrip.Domain.Entities
{
    public class Vehicle
    {
        public Guid Id { get; private set; }
        public string PlateNumber { get; private set; }
        public int Capacity { get; private set; }
        public bool IsActive { get; private set; }

        private Vehicle() { }

        public Vehicle(string plateNumber, int capacity)
        {
            Id = Guid.NewGuid();
            PlateNumber = plateNumber;
            Capacity = capacity;
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
