using DigiExam.Application.DTOs.CustomerDto;

namespace DigiExam.Application.ServiceInterfaces
{
    public interface ICustomerService
    {
        Task<ResponceCustomerDto?> GetByIdAsync(int id);
        Task<IEnumerable<ResponceCustomerDto>> GetAllAsync();
        Task<int> CreateAsync(CreateCustomerDto dto);
        Task<bool> UpdateAsync(UpdateCustomerDto dto);
        Task<bool> DeleteAsync(int id);

        Task<int> GetCustomerBalance(int customerId);
        Task<bool> AddAmountForCustomer(int customerId, int amount);
        Task<bool> SubAmountForCustomer(int customerId, int amount);


    }

}
