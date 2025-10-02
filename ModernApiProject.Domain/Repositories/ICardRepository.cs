using ModernApiProject.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Domain.Repositories
{
    public interface ICardRepository
    {
        Task<Card> GetByIdAsync(int cardID);
        Task<IEnumerable<Card>> GetAllAsync();
        Task AddAsync(Card card);
        Task UpdateAsync(Card card);
        Task DeleteAsync(int cardID);
    }
}