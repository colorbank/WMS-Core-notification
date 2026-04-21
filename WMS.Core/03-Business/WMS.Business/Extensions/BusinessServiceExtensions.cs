using Microsoft.Extensions.DependencyInjection;
using WMS.Business.Services.Config;
using WMS.Model.Interfaces.Config;

namespace WMS.Business.Extensions
{
    /// <summary>
    /// Extension Methods สำหรับ Register WMS Business Services
    /// 
    /// วัตถุประสงค์:
    /// - Centralize การ register business services
    /// - มี standard วิธีการ setup services
    /// - ง่ายต่อการ maintain และเพิ่ม services ใหม่
    /// </summary>
    public static class BusinessServiceExtensions
    {
        /// <summary>
        /// Register WMS Business Services ใน DI Container
        /// Services จะถูก register เป็น Scoped (สร้างใหม่ทุก HTTP request)
        /// 
        /// ตัวอย่างการใช้งาน:
        /// <code>
        /// // ใน Program.cs (หลังจาก AddWmsDataServices)
        /// builder.Services.AddWmsDataServices(builder.Configuration);
        /// builder.Services.AddWmsBusinessServices();
        /// </code>
        /// 
        /// Services ที่ถูก register:
        /// - IWmsConfigService -> WmsConfigService (Scoped)
        /// 
        /// Service Lifetime:
        /// - Scoped = สร้างใหม่ทุก HTTP request (แนะนำสำหรับ business services)
        /// - Singleton = instance เดียวตลอดอายุของ application
        /// - Transient = สร้างใหม่ทุกครั้งที่ inject
        /// </summary>
        /// <param name="services">IServiceCollection จาก ASP.NET Core DI</param>
        /// <returns>IServiceCollection เพื่อ method chaining</returns>
        public static IServiceCollection AddWmsBusinessServices(
            this IServiceCollection services)
        {
            // Register Config Services
            // ใช้ Scoped เพราะ:
            // - แต่ละ HTTP request ควรได้ service instance ของตัวเอง
            // - ไม่ share state ระหว่าง requests (thread-safe)
            // - Connection pooling จัดการโดย IDbConnectionFactory อยู่แล้ว
            services.AddScoped<IWmsConfigService, WmsConfigService>();
            
            // เพิ่ม services อื่น ๆ ตามต้องการ
            // ตัวอย่าง:
            // services.AddScoped<IWarehouseService, WarehouseService>();
            // services.AddScoped<IInventoryService, InventoryService>();
            // services.AddScoped<IOrderService, OrderService>();
            
            return services;
        }
    }
}
