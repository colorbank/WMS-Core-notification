using System.Data;
using Dapper;
using Polly;
using Polly.Retry;
using WMS.Framework.Data.Configuration;
using WMS.Framework.Data.Enums;
using WMS.Framework.Data.Interfaces;
using WMS.Framework.Data.Providers;
using WMS.Framework.Data.UnitOfWork;

namespace WMS.Framework.Data.Factories
{
    /// <summary>
    /// Factory implementation สำหรับสร้าง Database Connection พร้อม Retry Policy
    /// </summary>
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly IDbConnectionProvider _connectionProvider;
        private readonly DbConnectionOptions _options;
        private readonly AsyncRetryPolicy _retryPolicy;

        public DbConnectionFactory(DbConnectionOptions options)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));

            if (string.IsNullOrWhiteSpace(_options.ConnectionString))
                throw new ArgumentException("Connection string is required.", nameof(options));

            _connectionProvider = CreateProvider(_options.ProviderType, _options.ConnectionString);
            _retryPolicy = CreateRetryPolicy();
        }

        private static IDbConnectionProvider CreateProvider(DbProviderType providerType, string connectionString)
        {
            return providerType switch
            {
                DbProviderType.SqlServer => new SqlServerConnectionProvider(connectionString),
                DbProviderType.PostgreSql => new PostgreSqlConnectionProvider(connectionString),
                _ => throw new NotSupportedException($"Provider type '{providerType}' is not supported.")
            };
        }

        private AsyncRetryPolicy CreateRetryPolicy()
        {
            return Policy
                .Handle<Exception>(IsTransientError)
                .WaitAndRetryAsync(
                    retryCount: _options.MaxRetryCount,
                    sleepDurationProvider: retryAttempt => 
                        TimeSpan.FromSeconds(_options.RetryDelaySeconds * retryAttempt),
                    onRetry: (exception, timeSpan, retryCount, context) =>
                    {
                        Console.WriteLine($"Retry {retryCount} after {timeSpan.TotalSeconds}s due to: {exception.Message}");
                    });
        }

        private static bool IsTransientError(Exception exception)
        {
            return exception switch
            {
                TimeoutException => true,
                System.Net.Sockets.SocketException => true,
                _ when exception.Message.Contains("timeout", StringComparison.OrdinalIgnoreCase) => true,
                _ when exception.Message.Contains("deadlock", StringComparison.OrdinalIgnoreCase) => true,
                _ when exception.Message.Contains("network", StringComparison.OrdinalIgnoreCase) => true,
                _ => false
            };
        }

        public IDbConnection CreateConnection()
        {
            return _connectionProvider.CreateConnection();
        }

        public IUnitOfWork BeginTransaction()
        {
            var connection = CreateConnection();
            return new DapperUnitOfWork(connection);
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? param = null, CancellationToken cancellationToken = default)
        {
            return await _retryPolicy.ExecuteAsync(async () =>
            {
                using var connection = CreateConnection();
                var commandDefinition = new CommandDefinition(
                    sql, 
                    param, 
                    commandTimeout: _options.CommandTimeoutSeconds,
                    cancellationToken: cancellationToken);
                
                return await connection.QueryAsync<T>(commandDefinition);
            });
        }

        public async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? param = null, CancellationToken cancellationToken = default)
        {
            return await _retryPolicy.ExecuteAsync(async () =>
            {
                using var connection = CreateConnection();
                var commandDefinition = new CommandDefinition(
                    sql, 
                    param, 
                    commandTimeout: _options.CommandTimeoutSeconds,
                    cancellationToken: cancellationToken);
                
                return await connection.QueryFirstOrDefaultAsync<T>(commandDefinition);
            });
        }

        public async Task<T?> ExecuteScalarAsync<T>(string sql, object? param = null, CancellationToken cancellationToken = default)
        {
            return await _retryPolicy.ExecuteAsync(async () =>
            {
                using var connection = CreateConnection();
                var commandDefinition = new CommandDefinition(
                    sql, 
                    param, 
                    commandTimeout: _options.CommandTimeoutSeconds,
                    cancellationToken: cancellationToken);
                
                return await connection.ExecuteScalarAsync<T>(commandDefinition);
            });
        }

        public async Task<int> ExecuteAsync(string sql, object? param = null, CancellationToken cancellationToken = default)
        {
            return await _retryPolicy.ExecuteAsync(async () =>
            {
                using var connection = CreateConnection();
                var commandDefinition = new CommandDefinition(
                    sql, 
                    param, 
                    commandTimeout: _options.CommandTimeoutSeconds,
                    cancellationToken: cancellationToken);
                
                return await connection.ExecuteAsync(commandDefinition);
            });
        }

        public async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
        {
            return await _connectionProvider.TestConnectionAsync(cancellationToken);
        }
    }
}
