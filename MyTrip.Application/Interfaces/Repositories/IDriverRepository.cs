using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyTrip.Domain.Entities;

namespace MyTrip.Application.Interfaces.Repositories
{
    public interface IDriverRepository
    {
        Task<Driver?> GetAvailableDriverAsync();
        Task<Driver?> GetByUserIdAsync(Guid userId);
    }
}
