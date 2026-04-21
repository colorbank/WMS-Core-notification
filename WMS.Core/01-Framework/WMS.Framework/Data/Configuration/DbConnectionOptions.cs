using Microsoft.Extensions.Configuration;
using WMS.Framework.Data.Enums;

namespace WMS.Framework.Data.Configuration
{
    /// <summary>
    /// Configuration options สำหรับ Database Connection
    /// </summary>
    public class DbConnectionOptions
    {
        public const string SectionName = "ConnectionStrings";

        /// <summary>
        /// Connection string key name
        /// </summary>
        public string ConnectionStringKey { get; set; } = "Dbconnection";

        /// <summary>
        /// Database provider type
        /// </summary>
        public DbProviderType ProviderType { get; set; } = DbProviderType.SqlServer;

        /// <summary>
        /// Connection string
        /// </summary>
        public string? ConnectionString { get; set; }

        /// <summary>
        /// จำนวนครั้งที่ retry เมื่อเกิด transient failure
        /// </summary>
        public int MaxRetryCount { get; set; } = 3;

        /// <summary>
        /// ระยะเวลา delay ระหว่างการ retry (วินาที)
        /// </summary>
        public int RetryDelaySeconds { get; set; } = 2;

        /// <summary>
        /// Command timeout (วินาที)
        /// </summary>
        public int CommandTimeoutSeconds { get; set; } = 30;

        /// <summary>
        /// สร้าง DbConnectionOptions จาก IConfiguration
        /// </summary>
        public static DbConnectionOptions FromConfiguration(IConfiguration configuration)
        {
            var options = new DbConnectionOptions();
            
            var connectionString = configuration.GetConnectionString(options.ConnectionStringKey);
            if (!string.IsNullOrEmpty(connectionString))
            {
                options.ConnectionString = connectionString;
            }

            var providerTypeString = configuration["ConnectionStrings:DbProvider"];
            if (!string.IsNullOrEmpty(providerTypeString) && 
                Enum.TryParse<DbProviderType>(providerTypeString, true, out var providerType))
            {
                options.ProviderType = providerType;
            }

            var maxRetryCount = configuration["ConnectionStrings:MaxRetryCount"];
            if (!string.IsNullOrEmpty(maxRetryCount) && int.TryParse(maxRetryCount, out var retryCount))
            {
                options.MaxRetryCount = retryCount;
            }

            var retryDelay = configuration["ConnectionStrings:RetryDelaySeconds"];
            if (!string.IsNullOrEmpty(retryDelay) && int.TryParse(retryDelay, out var delay))
            {
                options.RetryDelaySeconds = delay;
            }

            var commandTimeout = configuration["ConnectionStrings:CommandTimeoutSeconds"];
            if (!string.IsNullOrEmpty(commandTimeout) && int.TryParse(commandTimeout, out var timeout))
            {
                options.CommandTimeoutSeconds = timeout;
            }

            return options;
        }
    }
}
