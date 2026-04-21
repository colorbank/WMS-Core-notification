using Microsoft.Extensions.Diagnostics.HealthChecks;
using WMS.Framework.Data.Interfaces;

namespace WMS.Framework.Data.HealthChecks
{
    /// <summary>
    /// Health Check สำหรับตรวจสอบการเชื่อมต่อฐานข้อมูล
    /// </summary>
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public DatabaseHealthCheck(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var isConnected = await _connectionFactory.TestConnectionAsync(cancellationToken);

                if (isConnected)
                {
                    return HealthCheckResult.Healthy("Database connection is healthy.");
                }

                return HealthCheckResult.Unhealthy("Unable to connect to the database.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy(
                    "An error occurred while checking database health.",
                    ex);
            }
        }
    }
}
