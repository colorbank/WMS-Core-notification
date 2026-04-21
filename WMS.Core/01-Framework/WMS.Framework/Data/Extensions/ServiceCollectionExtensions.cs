using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using WMS.Framework.Data.Configuration;
using WMS.Framework.Data.Factories;
using WMS.Framework.Data.HealthChecks;
using WMS.Framework.Data.Interfaces;

namespace WMS.Framework.Data.Extensions
{
    /// <summary>
    /// Extension methods สำหรับการลงทะเบียน Database Connection Factory
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// เพิ่ม DbConnectionFactory เข้าไปใน Service Collection
        /// </summary>
        /// <param name="services">Service collection</param>
        /// <param name="configuration">Configuration</param>
        /// <param name="healthCheckName">ชื่อของ health check (optional)</param>
        /// <returns>Service collection</returns>
        public static IServiceCollection AddDbConnectionFactory(
            this IServiceCollection services,
            IConfiguration configuration,
            string? healthCheckName = "database")
        {
            var options = DbConnectionOptions.FromConfiguration(configuration);
            
            services.AddSingleton(options);
            services.AddSingleton<IDbConnectionFactory>(sp => new DbConnectionFactory(options));

            if (!string.IsNullOrEmpty(healthCheckName))
            {
                services.AddHealthChecks()
                    .AddCheck<DatabaseHealthCheck>(
                        healthCheckName,
                        failureStatus: HealthStatus.Unhealthy,
                        tags: new[] { "database", "ready" });
            }

            return services;
        }

        /// <summary>
        /// เพิ่ม DbConnectionFactory เข้าไปใน Service Collection พร้อม custom options
        /// </summary>
        /// <param name="services">Service collection</param>
        /// <param name="configureOptions">Action สำหรับ configure options</param>
        /// <param name="healthCheckName">ชื่อของ health check (optional)</param>
        /// <returns>Service collection</returns>
        public static IServiceCollection AddDbConnectionFactory(
            this IServiceCollection services,
            Action<DbConnectionOptions> configureOptions,
            string? healthCheckName = "database")
        {
            var options = new DbConnectionOptions();
            configureOptions(options);

            services.AddSingleton(options);
            services.AddSingleton<IDbConnectionFactory>(sp => new DbConnectionFactory(options));

            if (!string.IsNullOrEmpty(healthCheckName))
            {
                services.AddHealthChecks()
                    .AddCheck<DatabaseHealthCheck>(
                        healthCheckName,
                        failureStatus: HealthStatus.Unhealthy,
                        tags: new[] { "database", "ready" });
            }

            return services;
        }
    }
}
