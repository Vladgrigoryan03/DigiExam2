using DigiExam.Domain.RepositoryInterfaces;
using System.Data;
using System.Reflection;
using System.Text;
using Dapper;

namespace DigiExam.Infrastructure.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly IDbConnection _connection;

        private static readonly PropertyInfo[] _allProperties = GetAllProperties();
        private static readonly PropertyInfo[] _writableProperties = GetWritableProperties();
        protected static readonly string _selectColumns = GetSelectColumns();
        private static readonly string _cachedTableName = ToSnakeCase(GetTableName());
        private static readonly string _insertSql = GenerateInsertSql();
        private static readonly string _updateSql = GenerateUpdateSql();

        private readonly string _tableName;
        public BaseRepository(IDbConnection connection)
        {
            _connection = connection;
            _tableName = ToSnakeCase(GetTableName());

        }
        private static string GetTableName()
        {

            return typeof(T).Name;
        }
        private static string GenerateInsertSql()
        {
            var columns = string.Join(", ", _writableProperties.Select(p => ToSnakeCase(p.Name)));
            var paramNames = string.Join(", ", _writableProperties.Select(p => "@" + p.Name));
            return $"INSERT INTO {_cachedTableName} ({columns}) VALUES ({paramNames}) RETURNING id";
        }

        private static string GenerateUpdateSql()
        {
            var setClauses = string.Join(", ", _writableProperties.Select(p => $"{ToSnakeCase(p.Name)} = @{p.Name}"));
            return $"UPDATE {_cachedTableName} SET {setClauses} WHERE id = @Id";
        }


        private static PropertyInfo[] GetWritableProperties()
        {
            return typeof(T).GetProperties().Where(p => p.CanWrite && p.CanRead && p.Name != "Id").ToArray();
        }
        private static PropertyInfo[] GetAllProperties()
        {
            return typeof(T).GetProperties().Where(p => p.CanRead).ToArray();
        }
        private static string GetSelectColumns()
        {
            return string.Join(", ", _allProperties.Select(p => ToSnakeCase(p.Name)));
        }

        private static string ToSnakeCase(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            var result = new StringBuilder();
            for (int i = 0; i < input.Length; i++)
            {
                if (i > 0 && char.IsUpper(input[i]))
                {
                    result.Append('_');
                }
                result.Append(char.ToLower(input[i]));
            }
            return result.ToString();
        }
        public virtual async Task<int> CreateAsync(T entity)
        {
            return await _connection.ExecuteScalarAsync<int>(_insertSql, entity);
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var sql = $"DELETE FROM {_tableName} WHERE id = @id";
            var rowsAffected = await _connection.ExecuteAsync(sql, new { id });
            return rowsAffected > 0;
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            var sql = $"SELECT * FROM {_tableName}";
            return await _connection.QueryAsync<T>(sql);
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            var sql = $"SELECT * FROM {_tableName} WHERE id = @id";
            return await _connection.QuerySingleOrDefaultAsync<T>(sql, new { id });
        }

        public virtual async Task<bool> UpdateAsync(T entity)
        {
            var rowsAffected = await _connection.ExecuteAsync(_updateSql, entity);
            return rowsAffected > 0;
        }
    }
}

