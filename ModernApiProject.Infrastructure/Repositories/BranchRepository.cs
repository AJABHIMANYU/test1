using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class BranchRepository : IBranchRepository
    {
        private readonly ApplicationDbContext _context;

        public BranchRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Branch> GetByIdAsync(string name)
        {
            return await _context.Set<Branch>().FindAsync(name);
        }

        public async Task<IEnumerable<Branch>> GetAllAsync()
        {
            return await _context.Set<Branch>().ToListAsync();
        }

        public async Task AddAsync(Branch branch)
        {
            await _context.Set<Branch>().AddAsync(branch);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Branch branch)
        {
            _context.Entry(branch).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string name)
        {
            var branch = await GetByIdAsync(name);
            if (branch != null)
            {
                _context.Set<Branch>().Remove(branch);
                await _context.SaveChangesAsync();
            }
        }
    }
}