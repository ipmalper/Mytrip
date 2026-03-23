using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Domain.Entities;

namespace MyTrip.Application.Common.Interfaces
{
    public interface IJwtProvider
    {
        string GenerateToken(User user);
        string GenerateToken(User user, Guid driverId);
    }
}
