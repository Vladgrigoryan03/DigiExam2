using DigiExam.Domain.Entities;

namespace DigiExam.Domain.RepositoryInterfaces
{
    public interface ICustomerRepository : IBaseRepository<Customers>
    {
        Task<int> GetCustomerBalance(int customerId);
        Task<bool> AddAmountForCustomer(int customerId, int amount);
        Task<bool> SubAmountForCustomer(int customerId, int amount);
    }
}
