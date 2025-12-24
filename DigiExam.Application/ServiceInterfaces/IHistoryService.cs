using DigiExam.Application.DTOs.HistoryDto;

namespace DigiExam.Application.ServiceInterfaces
{
    public interface IHistoryService
    {
        Task<ResponceHistoryDto> GetByIdAsync(int id);
        Task<IEnumerable<ResponceHistoryDto>> GetAllAsync();
        Task<int> CreateAsync(CreateHistoryDto dto);
        Task<bool> UpdateAsync(UpdateHistoryDto dto);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<ResponceHistoryDto>> GetHistoriesByCustomerIdAsync(int customerId, int pageNumber = 1, int pageSize = 5);
    }
}
