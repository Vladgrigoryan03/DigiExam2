using AutoMapper;
using DigiExam.Application.DTOs.HistoryDto;
using DigiExam.Application.ServiceInterfaces;
using DigiExam.Domain.Entities;
using DigiExam.Domain.RepositoryInterfaces;

namespace DigiExam.Application.Services
{
    public class HistoryService : IHistoryService
    {
        private readonly IHistoryRepository _historyRepository;
        private readonly IMapper _mapper;

        public HistoryService(IHistoryRepository historyRepository, IMapper mapper)
        {
            _historyRepository = historyRepository;
            _mapper = mapper;
        }

        public virtual async Task<int> CreateAsync(CreateHistoryDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }
          
            var entity = _mapper.Map<Histories>(dto);
            entity.CreatedAt = DateTime.UtcNow;
            return await _historyRepository.CreateAsync(entity);
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid id");
            }
            var customer = await _historyRepository.GetByIdAsync(id);

            if (customer == null)
            {
                throw new ArgumentException("This id customer not found");
            }
            return await _historyRepository.DeleteAsync(id);
        }

        public virtual async Task<IEnumerable<ResponceHistoryDto>> GetAllAsync()
        {
            var customers = await _historyRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ResponceHistoryDto>>(customers);
        }

        public virtual async Task<ResponceHistoryDto> GetByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("This id customer not found");
            }
            var customer = await _historyRepository.GetByIdAsync(id);
            return _mapper.Map<ResponceHistoryDto>(customer);
        }



        public virtual async Task<bool> UpdateAsync(UpdateHistoryDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (dto.Id <= 0)
            {
                throw new ArgumentException("Invalid id");
            }

            var history = await _historyRepository.GetByIdAsync(dto.Id);

            if (history == null)
            {
                throw new ArgumentException($"Customer is {dto.Id} not found");
            }

            if (dto.SenderCustomerId.HasValue)
            {
                history.SenderCustomerId = dto.SenderCustomerId.Value;
            }

            if (dto.OperationType != null)
            {
                history.OperationType = dto.OperationType;
            }
            if (dto.Amount.HasValue)
            {
                history.Amount = dto.Amount.Value;
            }

            return await _historyRepository.UpdateAsync(history);
        }
        public virtual async Task<IEnumerable<ResponceHistoryDto>> GetHistoriesByCustomerIdAsync(int customerId, int pageNumber = 1, int pageSize = 5)
        {
            if (customerId <= 0)
            {
                throw new ArgumentException("Invalid id");
            }
            if (pageNumber < 1) { pageNumber = 1; }
            if (pageSize < 1 || pageSize > 100) { pageSize = 5; }

            var histories = await _historyRepository.GetHistoriesByCustomerIdAsync(customerId, pageNumber, pageSize);

            return _mapper.Map<IEnumerable<ResponceHistoryDto>>(histories);
        }

    }
}
