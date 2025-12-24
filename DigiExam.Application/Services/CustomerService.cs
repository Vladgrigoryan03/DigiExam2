using AutoMapper;
using DigiExam.Application.DTOs.CustomerDto;
using DigiExam.Application.DTOs.HistoryDto;
using DigiExam.Application.ServiceInterfaces;
using DigiExam.Domain.Entities;
using DigiExam.Domain.RepositoryInterfaces;

namespace DigiExam.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;
        private readonly IHistoryService _historyService;

        public CustomerService(ICustomerRepository customerRepository, IMapper mapper, IHistoryService historyService)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
            _historyService = historyService;
        }


        public virtual async Task<int> CreateAsync(CreateCustomerDto dto)
        {
            if(dto == null) 
            { 
                throw new ArgumentNullException(nameof(dto)); 
            }
            var entity = _mapper.Map<Customers>(dto);
            return await _customerRepository.CreateAsync(entity);
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
           if(id <= 0)
            {
                throw new ArgumentException("Invalid id");
            }
           var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null)
            {
                throw new ArgumentException("This id customer not found");
            }
            return await _customerRepository.DeleteAsync(id);
        }

        public virtual async Task<IEnumerable<ResponceCustomerDto>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ResponceCustomerDto>>(customers);
        }

        public virtual async Task<ResponceCustomerDto?> GetByIdAsync(int id)
        {
            if(id <= 0)
            {
                throw new ArgumentException("This id customer not found");
            }
            var customer = await _customerRepository.GetByIdAsync(id);
            return _mapper.Map<ResponceCustomerDto>(customer);
        }

        public virtual async Task<int> GetCustomerBalance(int customerId)
        {
            if(customerId <= 0)
            {
                throw new ArgumentException("Invalid id");
            }
            var customer = await _customerRepository.GetByIdAsync(customerId);

            if(customer == null)
            {
                throw new ArgumentException("This id customer not found");
            }

            return await _customerRepository.GetCustomerBalance(customerId);

        }


        public virtual async Task<bool> UpdateAsync(UpdateCustomerDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (dto.Id <= 0)
            {
                throw new ArgumentException("Invalid id");
            }

            var customer = await _customerRepository.GetByIdAsync(dto.Id);

            if (customer == null)
            {
                throw new ArgumentException($"Customer is {dto.Id} not found");
            }

            if(dto.FirstName != null)
            {
                customer.FirstName = dto.FirstName;
            }
            if (dto.LastName != null)
            {
                customer.LastName = dto.LastName;
            }
            if (dto.Email != null)
            {
                customer.Email = dto.Email;
            }

            return await _customerRepository.UpdateAsync(customer);
        }
        public virtual async Task<bool> AddAmountForCustomer(int customerId, int amount)
        {
            if(customerId <= 0)
            {
                throw new ArgumentException("Invalid id");
            }
            var customer = await _customerRepository.GetByIdAsync(customerId);

            if(customer == null)
            {
                throw new ArgumentException("This id customer not found");
            }

            if (amount <= 0)
            {
                throw new ArgumentException("Negative amount");
            }

            var entity = await _customerRepository.AddAmountForCustomer(customerId, amount);
            if(entity == false)
            {
                throw new Exception("Cancelled deposit");
            }
            var dto = new CreateHistoryDto
            {
                SenderCustomerId = customerId,
                OperationType = "Deposit",
                Amount = amount
            };

            await _historyService.CreateAsync(dto);
            return true;

            
        }
        public  virtual async Task<bool> SubAmountForCustomer(int customerId, int amount)
        {
            if (customerId <= 0)
            {
                throw new ArgumentException("Invalid id");
            }
            var customer = await _customerRepository.GetByIdAsync(customerId);

            if (customer == null)
            {
                throw new ArgumentException("This id customer not found");
            }

            if (amount <= 0)
            {
                throw new ArgumentException("Negative amount");
            }

            var entity = await _customerRepository.SubAmountForCustomer(customerId, amount);

            if (entity == false)
            {
                throw new Exception("Cancelled deposit");
            }

            var dto = new CreateHistoryDto
            {
                SenderCustomerId = customerId,
                OperationType = "Withdraw",
                Amount = amount
            };

            await _historyService.CreateAsync(dto);
            return true;


        }
    }
}
