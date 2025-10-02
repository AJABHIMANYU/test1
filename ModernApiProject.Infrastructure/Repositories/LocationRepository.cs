using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly ApplicationDbContext _context;

        public LocationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Location> GetByIdAsync(string address)
        {
            return await _context.Set<Location>().FindAsync(address);
        }

        public async Task<IEnumerable<Location>> GetAllAsync()
        {
            return await _context.Set<Location>().ToListAsync();
        }

        public async Task AddAsync(Location location)
        {
            await _context.Set<Location>().AddAsync(location);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Location location)
        {
            _context.Entry(location).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string address)
        {
            var location = await GetByIdAsync(address);
            if (location != null)
            {
                _context.Set<Location>().Remove(location);
                await _context.SaveChangesAsync();
            }
        }
    }
}