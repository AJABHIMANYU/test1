using ModernApiProject.Application.DTOs;
using System.Threading.Tasks;

namespace ModernApiProject.Application.Interfaces
{
    public interface ILibraryMgmtPkgService
    {
        Task<string> LoginCustomerAsync(string user, string pass);
        Task<string> LoginEmployeeAsync(string user, string pass);
        Task<string> ViewItemAsync(string auxItemID);
        Task<string> CustomerAccountAsync(int custoID);
        Task<string> EmployeeAccountAsync(int emploID);
        Task<string> RentItemAsync(int auxCard, string auxItemID, string itemType, System.DateTime auxDate);
        Task<string> PayFinesAsync(int auxCard, decimal money);
        Task<string> UpdateCustomerInfoAsync(int auxCustomer, int pNumber, string address, string newPass);
        Task<string> UpdateEmployeeInfoAsync(int auxEmployee, int pNumber, string address, string newPass, decimal newPayCheck, string newBranch);
        Task<string> AddCustomerAsync(CustomerDto customerDto);
        Task<string> AllMediaAsync(string mediaType);
        Task<string> HandleReturnsAsync(string auxItemID);
        Task<string> AddBookAsync(BookDto bookDto);
        Task<string> AddVideoAsync(VideoDto videoDto);
        Task<string> RemoveItemAsync(string auxItemID);
    }
}