using DigiExam.Domain.Entities;

namespace DigiExam.Domain.RepositoryInterfaces
{
    public interface IHistoryRepository : IBaseRepository<Histories>
    {
        Task<IEnumerable<Histories>> GetHistoriesByCustomerIdAsync(int customerId, int pageNumber = 1, int pageSize = 5);

    }
    
}
