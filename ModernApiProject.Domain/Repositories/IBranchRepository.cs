using ModernApiProject.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Domain.Repositories
{
    public interface IBranchRepository
    {
        Task<Branch> GetByIdAsync(string name);
        Task<IEnumerable<Branch>> GetAllAsync();
        Task AddAsync(Branch branch);
        Task UpdateAsync(Branch branch);
        Task DeleteAsync(string name);
    }
}