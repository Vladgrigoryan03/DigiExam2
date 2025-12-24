using Dapper;
using DigiExam.Domain.Entities;
using DigiExam.Domain.RepositoryInterfaces;
using System.Data;

namespace DigiExam.Infrastructure.Repositories
{
    public class CustomerRepository : BaseRepository<Customers>, ICustomerRepository
    {
        public CustomerRepository(IDbConnection connection) : base(connection)
        {
        }

        public virtual async Task<bool> AddAmountForCustomer(int customerId, int amount)
        {
            var sql = @"UPDATE customers SET balance = balance  + @amount WHERE id = @customerId";
                       

            var row = await _connection.ExecuteAsync(sql, new { customerId, amount });
            return row > 0;
        }

        public virtual async Task<int> GetCustomerBalance(int customerId)
        {
            var sql = @"SELECT c.balance FROM customers c
                        WHERE c.id = @customerId";

            return await _connection.ExecuteScalarAsync<int>(sql, new { customerId });
        }

        public virtual async Task<bool> SubAmountForCustomer(int customerId, int amount)
        {
            var sql = @"UPDATE customers SET balance = balance - amount WHERE id = @customerId";

            var row =  await _connection.ExecuteAsync(sql, new {customerId, amount});
            return row > 0;
        }
    }
}
