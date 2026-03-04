using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTrip.Domain.Common
{
    public readonly record struct Success
    {
        // Singleton para que siempre sea la misma instancia
        public static readonly Success Value = new();

        public Success() { }
    }
}
