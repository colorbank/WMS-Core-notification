using System.Data;
using Npgsql;
using WMS.Framework.Data.Interfaces;

namespace WMS.Framework.Data.Providers
{
    /// <summary>
    /// PostgreSQL connection provider
    /// </summary>
    public class PostgreSqlConnectionProvider : IDbConnectionProvider
    {
        private readonly string _connectionString;

        public PostgreSqlConnectionProvider(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString));

            _connectionString = connectionString;
        }

        public IDbConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                using var connection = CreateConnection();
                await ((NpgsqlConnection)connection).OpenAsync(cancellationToken);
                return connection.State == ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }
    }
}
