using ModernApiProject.Application.DTOs;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Domain.Entities;
using ModernApiProject.Domain.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ModernApiProject.Application.Services
{
    public class LibraryMgmtPkgService : ILibraryMgmtPkgService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ICardRepository _cardRepository;
        private readonly IRentRepository _rentRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IVideoRepository _videoRepository;

        public LibraryMgmtPkgService(ICustomerRepository customerRepository, IEmployeeRepository employeeRepository, ICardRepository cardRepository, IRentRepository rentRepository, IBookRepository bookRepository, IVideoRepository videoRepository)
        {
            _customerRepository = customerRepository;
            _employeeRepository = employeeRepository;
            _cardRepository = cardRepository;
            _rentRepository = rentRepository;
            _bookRepository = bookRepository;
            _videoRepository = videoRepository;
        }

        public async Task<string> LoginCustomerAsync(string user, string pass)
        {
            var customer = await _customerRepository.GetAllAsync();
            var foundCustomer = customer.FirstOrDefault(c => c.UserName == user);
            if (foundCustomer != null && foundCustomer.Password == pass)
            {
                return $"User {user} login successful";
            }
            return "Incorrect username or password";
        }

        public async Task<string> LoginEmployeeAsync(string user, string pass)
        {
            var employee = await _employeeRepository.GetAllAsync();
            var foundEmployee = employee.FirstOrDefault(e => e.UserName == user);
            if (foundEmployee != null && foundEmployee.Password == pass)
            {
                return $"User {user} login successful";
            }
            return "Incorrect username or password";
        }

        public async Task<string> ViewItemAsync(string auxItemID)
        {
            var book = await _bookRepository.GetByIdAsync(auxItemID);
            if (book != null)
            {
                return $"BOOK {auxItemID} INFO\nISBN: {book.ISBN}\nSTATE: {book.State}\nAVALABILITY: {book.Avalability}\nDEBY COST: {book.DebyCost}\nLOST COST: {book.LostCost}\nADDRESS: {book.Address}";
            }

            var video = await _videoRepository.GetByIdAsync(auxItemID);
            if (video != null)
            {
                return $"VIDEO {auxItemID} INFO\nTITLE: {video.Title}\nYEAR: {video.Year}\nSTATE: {video.State}\nAVALABILITY: {video.Avalability}\nDEBY COST: {video.DebyCost}\nLOST COST: {video.LostCost}\nADDRESS: {video.Address}";
            }

            return "Item not found";
        }

        public async Task<string> CustomerAccountAsync(int custoID)
        {
            var customer = await _customerRepository.GetByIdAsync(custoID);
            if (customer == null)
            {
                return "NOT DATA FOUND";
            }

            var card = await _cardRepository.GetByIdAsync(customer.CardNumber);
            var rents = await _rentRepository.GetAllAsync();
            var rentedItems = rents.Where(r => r.CardID == customer.CardNumber).ToList();

            string rentedInfo = rentedItems.Count > 0 ? $"The user has {rentedItems.First().ItemID} rented" : "This user has no rents";
            return $"The user card is {customer.CardNumber}\n{rentedInfo}\nThe user fines are {card.Fines}";
        }

        public async Task<string> EmployeeAccountAsync(int emploID)
        {
            var employee = await _employeeRepository.GetByIdAsync(emploID);
            if (employee == null)
            {
                return "NOT DATA FOUND";
            }

            var card = await _cardRepository.GetByIdAsync(employee.CardNumber);
            var rents = await _rentRepository.GetAllAsync();
            var rentedItems = rents.Where(r => r.CardID == employee.CardNumber).ToList();

            string rentedInfo = rentedItems.Count > 0 ? $"The user has {rentedItems.First().ItemID} rented" : "This user has no rents";
            return $"The user card is {employee.CardNumber}\n{rentedInfo}\nThe user fines are {card.Fines}";
        }

        public async Task<string> RentItemAsync(int auxCard, string auxItemID, string itemType, DateTime auxDate)
        {
            var card = await _cardRepository.GetByIdAsync(auxCard);
            if (card == null || card.Status != "A")
            {
                return "The user is blocked";
            }

            if (itemType == "book")
            {
                var book = await _bookRepository.GetByIdAsync(auxItemID);
                if (book != null && book.Avalability == "A")
                {
                    book.Avalability = "O";
                    await _bookRepository.UpdateAsync(book);
                    await _rentRepository.AddAsync(new Rent { CardID = auxCard, ItemID = auxItemID, ApporpriationDate = DateTime.Now, ReturnDate = auxDate });
                    return $"Item {auxItemID} rented";
                }
                return "The item is already rented";
            }
            else if (itemType == "video")
            {
                var video = await _videoRepository.GetByIdAsync(auxItemID);
                if (video != null && video.Avalability == "A")
                {
                    video.Avalability = "O";
                    await _videoRepository.UpdateAsync(video);
                    await _rentRepository.AddAsync(new Rent { CardID = auxCard, ItemID = auxItemID, ApporpriationDate = DateTime.Now, ReturnDate = auxDate });
                    return $"Item {auxItemID} rented";
                }
                return "The item is already rented";
            }
            return "Invalid item type";
        }

        public async Task<string> PayFinesAsync(int auxCard, decimal money)
        {
            var card = await _cardRepository.GetByIdAsync(auxCard);
            if (card == null)
            {
                return "Card not found";
            }

            if (card.Fines < money)
            {
                decimal total = money - card.Fines;
                card.Status = "A";
                card.Fines = 0;
                await _cardRepository.UpdateAsync(card);
                return $"YOU PAY ALL YOUR FINES AND YOU HAVE {total} MONEY BACK";
            }
            else if (card.Fines == money)
            {
                card.Status = "A";
                card.Fines = 0;
                await _cardRepository.UpdateAsync(card);
                return "YOU PAY ALL YOUR FINES";
            }
            else
            {
                decimal total = card.Fines - money;
                card.Fines = total;
                await _cardRepository.UpdateAsync(card);
                return $"YOU WILL NEED TO PAY {total} MORE DOLLARS TO UNLOCK YOUR CARD";
            }
        }

        public async Task<string> UpdateCustomerInfoAsync(int auxCustomer, int pNumber, string address, string newPass)
        {
            var customer = await _customerRepository.GetByIdAsync(auxCustomer);
            if (customer == null)
            {
                return "Customer not found";
            }

            customer.Phone = pNumber;
            customer.CustomerAddress = address;
            customer.Password = newPass;
            await _customerRepository.UpdateAsync(customer);
            return "Customer information updated";
        }

        public async Task<string> UpdateEmployeeInfoAsync(int auxEmployee, int pNumber, string address, string newPass, decimal newPayCheck, string newBranch)
        {
            var employee = await _employeeRepository.GetByIdAsync(auxEmployee);
            if (employee == null)
            {
                return "Employee not found";
            }

            employee.Phone = pNumber;
            employee.EmployeeAddress = address;
            employee.Password = newPass;
            employee.Paycheck = newPayCheck;
            employee.BranchName = newBranch;
            await _employeeRepository.UpdateAsync(employee);
            return "Employee information updated";
        }

        public async Task<string> AddCustomerAsync(CustomerDto customerDto)
        {
            var customer = new Customer
            {
                CustomerID = customerDto.CustomerID,
                Name = customerDto.Name,
                CustomerAddress = customerDto.CustomerAddress,
                Phone = customerDto.Phone,
                Password = customerDto.Password,
                UserName = customerDto.UserName,
                DateSignUp = DateTime.Now,
                CardNumber = customerDto.CardNumber
            };

            await _customerRepository.AddAsync(customer);
            await _cardRepository.AddAsync(new Card { CardID = customerDto.CardNumber, Status = "A", Fines = 0 });
            return "Customer added successfully";
        }

        public async Task<string> AllMediaAsync(string mediaType)
        {
            if (mediaType == "books")
            {
                var books = await _bookRepository.GetAllAsync();
                return string.Join("\n", books.Select(b => $"{b.ISBN} {b.BookID} {b.State} {b.Avalability} {b.DebyCost} {b.LostCost} {b.Address}"));
            }
            else if (mediaType == "videos")
            {
                var videos = await _videoRepository.GetAllAsync();
                return string.Join("\n", videos.Select(v => $"{v.Title} {v.Year} {v.VideoID} {v.State} {v.Avalability} {v.DebyCost} {v.LostCost} {v.Address}"));
            }
            return "TYPE INCORRECT, you must choose between books or videos";
        }

        public async Task<string> HandleReturnsAsync(string auxItemID)
        {
            var rent = await _rentRepository.GetByIdAsync(auxItemID);
            if (rent == null)
            {
                return "This item is not rented at the moment";
            }

            await _rentRepository.DeleteAsync(rent.CardID, auxItemID);

            var book = await _bookRepository.GetByIdAsync(auxItemID);
            if (book != null)
            {
                book.Avalability = "A";
                await _bookRepository.UpdateAsync(book);
                return $"The book {auxItemID} is now available.";
            }

            var video = await _videoRepository.GetByIdAsync(auxItemID);
            if (video != null)
            {
                video.Avalability = "A";
                await _videoRepository.UpdateAsync(video);
                return $"The video {auxItemID} is now available.";
            }

            return "Item ID incorrect";
        }

        public async Task<string> AddBookAsync(BookDto bookDto)
        {
            var book = new Book
            {
                ISBN = bookDto.ISBN,
                BookID = bookDto.BookID,
                State = bookDto.State,
                Avalability = "A",
                DebyCost = bookDto.DebyCost,
                LostCost = bookDto.LostCost,
                Address = bookDto.Address
            };

            await _bookRepository.AddAsync(book);
            return "Book inserted correctly";
        }

        public async Task<string> AddVideoAsync(VideoDto videoDto)
        {
            var video = new Video
            {
                Title = videoDto.Title,
                Year = videoDto.Year,
                VideoID = videoDto.VideoID,
                State = videoDto.State,
                Avalability = "A",
                DebyCost = videoDto.DebyCost,
                LostCost = videoDto.LostCost,
                Address = videoDto.Address
            };

            await _videoRepository.AddAsync(video);
            return "Video inserted correctly";
        }

        public async Task<string> RemoveItemAsync(string auxItemID)
        {
            var book = await _bookRepository.GetByIdAsync(auxItemID);
            if (book != null)
            {
                await _bookRepository.DeleteAsync(auxItemID);
                return "Book removed correctly";
            }

            var video = await _videoRepository.GetByIdAsync(auxItemID);
            if (video != null)
            {
                await _videoRepository.DeleteAsync(auxItemID);
                return "Video removed correctly";
            }

            return "Item not found";
        }
    }
}