using ModernApiProject.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Domain.Repositories
{
    public interface ICustomerRepository
    {
        Task<Customer> GetByIdAsync(int customerID);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task DeleteAsync(int customerID);
    }
}