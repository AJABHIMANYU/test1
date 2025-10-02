using ModernApiProject.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModernApiProject.Domain.Repositories
{
    public interface IEmployeeRepository
    {
        Task<Employee> GetByIdAsync(int employeeID);
        Task<IEnumerable<Employee>> GetAllAsync();
        Task AddAsync(Employee employee);
        Task UpdateAsync(Employee employee);
        Task DeleteAsync(int employeeID);
    }
}