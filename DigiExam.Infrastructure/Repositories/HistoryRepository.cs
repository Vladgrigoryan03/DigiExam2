using Dapper;
using DigiExam.Domain.Entities;
using DigiExam.Domain.RepositoryInterfaces;
using System.Data;

namespace DigiExam.Infrastructure.Repositories
{
    public class HistoryRepository : BaseRepository<Histories>, IHistoryRepository
    {
        public HistoryRepository(IDbConnection connection) : base(connection)
        {
        }

        public virtual async Task<IEnumerable<Histories>> GetHistoriesByCustomerIdAsync(int customerId, int pageNumber = 1, int pageSize = 5)
        {
            int offset = (pageNumber - 1) * pageSize;
            var sql = @"SELECT * FROM histories h
               WHERE h.sender_customer_id = @CustomerId
               ORDER BY h.created_at DESC
               LIMIT @PageSize OFFSET @Offset";

            return await _connection.QueryAsync<Histories>(sql,
                new { CustomerId = customerId, PageSize = pageSize, Offset = offset });
        }
    }
}
