using DigiExam.Domain.RepositoryInterfaces;
using DigiExam.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using System.Data;

namespace DigiExam.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
           this IServiceCollection services,
           IConfiguration configuration)
        {
            services.AddScoped<IDbConnection>(sp =>
            {
                var cs = configuration.GetConnectionString("DefaultConnection");
                if (string.IsNullOrEmpty(cs))
                    throw new InvalidOperationException("Database connection string 'DefaultConnection' is not configured.");
                return new NpgsqlConnection(cs);
            });

            RegisterRepositories(services);
            return services;
        }

        private static void RegisterRepositories(IServiceCollection services)
        {
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IHistoryRepository, HistoryRepository>();
        }
    }
}
