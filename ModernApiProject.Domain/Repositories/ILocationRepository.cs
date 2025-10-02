using ModernApiProject.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Domain.Repositories
{
    public interface ILocationRepository
    {
        Task<Location> GetByIdAsync(string address);
        Task<IEnumerable<Location>> GetAllAsync();
        Task AddAsync(Location location);
        Task UpdateAsync(Location location);
        Task DeleteAsync(string address);
    }
}