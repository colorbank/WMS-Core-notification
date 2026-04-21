using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WMS.Framework.Data.Configuration;
using WMS.Framework.Data.Factories;
using WMS.Framework.Data.Interfaces;

namespace WMS.Framework.Data.Extensions
{
    /// <summary>
    /// Extension Methods สำหรับ Register WMS Data Services
    /// ใช้สำหรับ Centralize การตั้งค่า Database Connection และ Services
    /// 
    /// วัตถุประสงค์:
    /// - ลด boilerplate code ในการสร้าง database connection
    /// - มี standard วิธีการ setup services ทั่วทั้ง solution
    /// - สามารถใช้ได้ทั้งใน API, Web, Test, และ Console App
    /// </summary>
    public static class WmsServiceExtensions
    {
        /// <summary>
        /// Register WMS Data Services (DbConnectionFactory) ใน DI Container
        /// สำหรับใช้ใน ASP.NET Core (API/Web)
        /// 
        /// ตัวอย่างการใช้งาน:
        /// <code>
        /// // ใน Program.cs
        /// builder.Services.AddWmsDataServices(builder.Configuration);
        /// </code>
        /// 
        /// Services ที่ถูก register:
        /// - DbConnectionOptions (Singleton)
        /// - IDbConnectionFactory (Singleton) - ใช้ connection pooling ภายใน
        /// </summary>
        /// <param name="services">IServiceCollection จาก ASP.NET Core DI</param>
        /// <param name="configuration">IConfiguration (appsettings.json)</param>
        /// <returns>IServiceCollection เพื่อ method chaining</returns>
        public static IServiceCollection AddWmsDataServices(
            this IServiceCollection services, 
            IConfiguration configuration)
        {
            // 1. โหลดและ Register DbConnectionOptions
            // - อ่านค่า ConnectionString, DbProvider, MaxRetryCount ฯลฯ จาก appsettings.json
            // - Register เป็น Singleton เพราะเป็น configuration ที่ไม่เปลี่ยน
            var dbOptions = DbConnectionOptions.FromConfiguration(configuration);
            services.AddSingleton(dbOptions);
            
            // 2. Register DbConnectionFactory เป็น Singleton
            // - Singleton เหมาะสมเพราะ factory ไม่มี state
            // - Connection pooling จัดการโดย ADO.NET อยู่แล้ว
            // - แต่ละ request จะได้ connection จาก pool อัตโนมัติ
            services.AddSingleton<IDbConnectionFactory>(sp => 
                new DbConnectionFactory(dbOptions));
            
            return services;
        }
        
        /// <summary>
        /// สร้าง IDbConnectionFactory โดยตรง (ไม่ใช้ DI Container)
        /// สำหรับ Test/Console App ที่ไม่ต้องการ DI
        /// 
        /// ตัวอย่างการใช้งาน:
        /// <code>
        /// var config = WmsServiceExtensions.LoadConfiguration();
        /// var factory = WmsServiceExtensions.CreateConnectionFactory(config);
        /// var service = new WmsConfigService(factory);
        /// </code>
        /// 
        /// วิธีนี้เหมาะกับ:
        /// - Integration Tests ที่ต้องการ control การสร้าง services เอง
        /// - Console Applications แบบง่าย ๆ
        /// - Utility scripts
        /// </summary>
        /// <param name="configuration">IConfiguration จาก ConfigurationBuilder</param>
        /// <returns>IDbConnectionFactory instance พร้อมใช้งาน</returns>
        public static IDbConnectionFactory CreateConnectionFactory(
            IConfiguration configuration)
        {
            // อ่าน options จาก configuration และสร้าง factory ทันที
            var options = DbConnectionOptions.FromConfiguration(configuration);
            return new DbConnectionFactory(options);
        }
        
        /// <summary>
        /// Helper method สำหรับโหลด Configuration จาก appsettings.json
        /// ใช้ใน Test/Console App
        /// 
        /// ตัวอย่างการใช้งาน:
        /// <code>
        /// // แบบ Default (ใช้ directory ปัจจุบัน และ appsettings.json)
        /// var config = WmsServiceExtensions.LoadConfiguration();
        /// 
        /// // แบบกำหนด path และชื่อไฟล์เอง
        /// var config = WmsServiceExtensions.LoadConfiguration(
        ///     "D:/MyApp", 
        ///     "appsettings.Test.json"
        /// );
        /// </code>
        /// 
        /// Features:
        /// - รองรับ Environment-specific config (appsettings.Development.json, etc.)
        /// - รองรับ Environment Variables
        /// - ใช้ ASPNETCORE_ENVIRONMENT environment variable
        /// </summary>
        /// <param name="basePath">Base directory (default: current directory)</param>
        /// <param name="fileName">Config file name (default: appsettings.json)</param>
        /// <returns>IConfiguration instance พร้อมใช้งาน</returns>
        public static IConfiguration LoadConfiguration(
            string? basePath = null, 
            string fileName = "appsettings.json")
        {
            // ถ้าไม่ระบุ basePath ใช้ directory ปัจจุบัน
            basePath ??= Directory.GetCurrentDirectory();
            
            return new ConfigurationBuilder()
                .SetBasePath(basePath)
                // 1. โหลด base config file (appsettings.json)
                .AddJsonFile(fileName, optional: false, reloadOnChange: false)
                // 2. โหลด environment-specific config (appsettings.Development.json)
                //    ถ้าไม่มีก็ไม่ error (optional: true)
                .AddJsonFile(
                    $"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", 
                    optional: true, 
                    reloadOnChange: false)
                // 3. โหลด Environment Variables (override config files)
                .AddEnvironmentVariables()
                .Build();
        }
    }
}
