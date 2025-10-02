using Microsoft.AspNetCore.Mvc;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Application.DTOs;
using System.Threading.Tasks;

namespace ModernApiProject.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibraryMgmtPkgController : ControllerBase
    {
        private readonly ILibraryMgmtPkgService _libraryMgmtPkgService;

        public LibraryMgmtPkgController(ILibraryMgmtPkgService libraryMgmtPkgService)
        {
            _libraryMgmtPkgService = libraryMgmtPkgService;
        }

        [HttpPost("loginCustomer")]
        public async Task<IActionResult> LoginCustomerAsync([FromBody] string user, [FromBody] string pass)
        {
            var result = await _libraryMgmtPkgService.LoginCustomerAsync(user, pass);
            return Ok(result);
        }

        [HttpPost("loginEmployee")]
        public async Task<IActionResult> LoginEmployeeAsync([FromBody] string user, [FromBody] string pass)
        {
            var result = await _libraryMgmtPkgService.LoginEmployeeAsync(user, pass);
            return Ok(result);
        }

        [HttpGet("viewItem/{auxItemID}")]
        public async Task<IActionResult> ViewItemAsync(string auxItemID)
        {
            var result = await _libraryMgmtPkgService.ViewItemAsync(auxItemID);
            return Ok(result);
        }

        [HttpGet("customerAccount/{custoID}")]
        public async Task<IActionResult> CustomerAccountAsync(int custoID)
        {
            var result = await _libraryMgmtPkgService.CustomerAccountAsync(custoID);
            return Ok(result);
        }

        [HttpGet("employeeAccount/{emploID}")]
        public async Task<IActionResult> EmployeeAccountAsync(int emploID)
        {
            var result = await _libraryMgmtPkgService.EmployeeAccountAsync(emploID);
            return Ok(result);
        }

        [HttpPost("rentItem")]
        public async Task<IActionResult> RentItemAsync([FromBody] int auxCard, [FromBody] string auxItemID, [FromBody] string itemType, [FromBody] System.DateTime auxDate)
        {
            var result = await _libraryMgmtPkgService.RentItemAsync(auxCard, auxItemID, itemType, auxDate);
            return Ok(result);
        }

        [HttpPost("payFines")]
        public async Task<IActionResult> PayFinesAsync([FromBody] int auxCard, [FromBody] decimal money)
        {
            var result = await _libraryMgmtPkgService.PayFinesAsync(auxCard, money);
            return Ok(result);
        }

        [HttpPut("updateCustomerInfo")]
        public async Task<IActionResult> UpdateCustomerInfoAsync([FromBody] int auxCustomer, [FromBody] int pNumber, [FromBody] string address, [FromBody] string newPass)
        {
            var result = await _libraryMgmtPkgService.UpdateCustomerInfoAsync(auxCustomer, pNumber, address, newPass);
            return Ok(result);
        }

        [HttpPut("updateEmployeeInfo")]
        public async Task<IActionResult> UpdateEmployeeInfoAsync([FromBody] int auxEmployee, [FromBody] int pNumber, [FromBody] string address, [FromBody] string newPass, [FromBody] decimal newPayCheck, [FromBody] string newBranch)
        {
            var result = await _libraryMgmtPkgService.UpdateEmployeeInfoAsync(auxEmployee, pNumber, address, newPass, newPayCheck, newBranch);
            return Ok(result);
        }

        [HttpPost("addCustomer")]
        public async Task<IActionResult> AddCustomerAsync([FromBody] CustomerDto customerDto)
        {
            var result = await _libraryMgmtPkgService.AddCustomerAsync(customerDto);
            return Ok(result);
        }

        [HttpGet("allMedia/{mediaType}")]
        public async Task<IActionResult> AllMediaAsync(string mediaType)
        {
            var result = await _libraryMgmtPkgService.AllMediaAsync(mediaType);
            return Ok(result);
        }

        [HttpPost("handleReturns")]
        public async Task<IActionResult> HandleReturnsAsync([FromBody] string auxItemID)
        {
            var result = await _libraryMgmtPkgService.HandleReturnsAsync(auxItemID);
            return Ok(result);
        }

        [HttpPost("addBook")]
        public async Task<IActionResult> AddBookAsync([FromBody] BookDto bookDto)
        {
            var result = await _libraryMgmtPkgService.AddBookAsync(bookDto);
            return Ok(result);
        }

        [HttpPost("addVideo")]
        public async Task<IActionResult> AddVideoAsync([FromBody] VideoDto videoDto)
        {
            var result = await _libraryMgmtPkgService.AddVideoAsync(videoDto);
            return Ok(result);
        }

        [HttpDelete("removeItem/{auxItemID}")]
        public async Task<IActionResult> RemoveItemAsync(string auxItemID)
        {
            var result = await _libraryMgmtPkgService.RemoveItemAsync(auxItemID);
            return Ok(result);
        }
    }
}
