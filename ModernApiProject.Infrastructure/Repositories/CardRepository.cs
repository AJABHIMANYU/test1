using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Infrastructure.Repositories
{
    public class CardRepository : ICardRepository
    {
        private readonly ApplicationDbContext _context;

        public CardRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Card> GetByIdAsync(int cardID)
        {
            return await _context.Set<Card>().FindAsync(cardID);
        }

        public async Task<IEnumerable<Card>> GetAllAsync()
        {
            return await _context.Set<Card>().ToListAsync();
        }

        public async Task AddAsync(Card card)
        {
            await _context.Set<Card>().AddAsync(card);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Card card)
        {
            _context.Entry(card).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int cardID)
        {
            var card = await GetByIdAsync(cardID);
            if (card != null)
            {
                _context.Set<Card>().Remove(card);
                await _context.SaveChangesAsync();
            }
        }
    }
}