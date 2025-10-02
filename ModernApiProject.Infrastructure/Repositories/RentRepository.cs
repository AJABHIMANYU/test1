using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class RentRepository : IRentRepository
    {
        private readonly ApplicationDbContext _context;

        public RentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Rent> GetByIdAsync(int cardID, string itemID)
        {
            return await _context.Set<Rent>().FindAsync(cardID, itemID);
        }

        public async Task<IEnumerable<Rent>> GetAllAsync()
        {
            return await _context.Set<Rent>().ToListAsync();
        }

        public async Task AddAsync(Rent rent)
        {
            await _context.Set<Rent>().AddAsync(rent);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Rent rent)
        {
            _context.Entry(rent).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int cardID, string itemID)
        {
            var rent = await GetByIdAsync(cardID, itemID);
            if (rent != null)
            {
                _context.Set<Rent>().Remove(rent);
                await _context.SaveChangesAsync();
            }
        }
    }
}