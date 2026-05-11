using System.Data;
using Npgsql;

namespace TransactionApi.Data
{
    public class PostgreSqlConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public PostgreSqlConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PostgreSql")
                ?? throw new InvalidOperationException(
                    "Connection string 'PostgreSql' was not found.");
        }

        public IDbConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }
    }
}
