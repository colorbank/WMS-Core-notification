using System.Data;
using Microsoft.Data.SqlClient;
using WMS.Framework.Data.Interfaces;

namespace WMS.Framework.Data.Providers
{
    /// <summary>
    /// SQL Server connection provider
    /// </summary>
    public class SqlServerConnectionProvider : IDbConnectionProvider
    {
        private readonly string _connectionString;

        public SqlServerConnectionProvider(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString));

            _connectionString = connectionString;
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                using var connection = CreateConnection();
                await ((SqlConnection)connection).OpenAsync(cancellationToken);
                return connection.State == ConnectionState.Open;
            }
            catch
            {
                return false;
            }
        }
    }
}
