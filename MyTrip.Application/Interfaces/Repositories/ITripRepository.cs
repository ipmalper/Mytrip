using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Domain.Entities;

namespace MyTrip.Application.Interfaces.Repositories
{
    public interface ITripRepository
    {
        Task<bool> ExistsForChildAtAsync(Guid childId, DateTime dateTime);
        Task AddAsync(Trip trip);
        Task<Trip?> GetByIdAsync(Guid tripId);
        Task UpdateAsync(Trip trip);
    }
}
