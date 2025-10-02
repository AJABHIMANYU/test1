using ModernApiProject.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Domain.Repositories
{
    public interface IRentRepository
    {
        Task<Rent> GetByIdAsync(int cardID, string itemID);
        Task<IEnumerable<Rent>> GetAllAsync();
        Task AddAsync(Rent rent);
        Task UpdateAsync(Rent rent);
        Task DeleteAsync(int cardID, string itemID);
    }
}