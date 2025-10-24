using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace AntDemo.Infrastructure.DbContext
{
    public class DapperDbContext
    {
        private readonly string _connectionString;

        public DapperDbContext(IConfiguration configuration)
        {
            string? connectionStringTemplate = configuration.GetConnectionString("PostgresConnection") ??
                throw new InvalidOperationException("Connection string 'PostgresConnection' not found in configuration.");

            var builder = new NpgsqlConnectionStringBuilder(connectionStringTemplate);

            string? host = Environment.GetEnvironmentVariable("POSTGRES_HOST");
            string? password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");

            if (!string.IsNullOrEmpty(host))
            {
                builder.Host = host;
            }

            if (!string.IsNullOrEmpty(password))
            {
                builder.Password = password;
            }

            _connectionString = builder.ConnectionString;
        }

        public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
    }
}
