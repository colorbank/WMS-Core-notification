using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using WMS.Business.Infrastructure;
using WMS.Business.Models.LineNotification;
using WMS.Business.Repositories.LineNotification;
using WMS.Business.Repositories.LineNotification.Interfaces;
using WMS.Business.Services.LineNotification;
using WMS.Business.Services.LineNotification.Interfaces;
using WMS.Business.Services.Notification;
using WMS.Framework.Interfaces.Notification;

namespace WMS.Business.Extensions;

/// <summary>
/// Extension methods สำหรับ IServiceCollection
/// ใช้สำหรับ register services ใน DI container
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Register Business Layer Services ลงใน DI container
    /// </summary>
    /// <param name="services">IServiceCollection instance</param>
    /// <returns>IServiceCollection สำหรับ method chaining</returns>
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        // =====================================================
        // Configure Dapper Type Mapping
        // =====================================================
        // Phase 3 Fix: ให้ Dapper รองรับ [Column] attribute
        ConfigureDapperTypeMapping();

        // =====================================================
        // Register AutoMapper Profiles
        // =====================================================
        // Note: ProductMappingProfile และ CategoryMappingProfile ถูกลบออกแล้ว
        // จะเพิ่มกลับมา profiles ใหม่ในอนาคต
        // services.AddAutoMapper(typeof(SomeProfile).Assembly);

        // =====================================================
        // Register FluentValidation Validators
        // =====================================================
        // Note: Product และ Category validators ถูกลบออกแล้ว
        // จะเพิ่มกลับมา validators ใหม่ในอนาคต

        // =====================================================
        // Register Business Services
        // =====================================================
        // Note: IProductService และ ICategoryService ถูกลบออกแล้ว
        
        // =====================================================
        // Register LINE Notification Services
        // =====================================================
        services.AddScoped<ILineNotificationService, LineNotificationService>();
        
        // Register LINE Notification Configuration Service
        // ใช้สำหรับดึงค่า config จาก database (SYS_NogifyConfig)
        // มี Cache 60 นาทีเพื่อลด database queries
        services.AddScoped<INotifyConfigService, NotifyConfigService>();

        // =====================================================
        // Register LINE GroupID Update Feature Services (Phase 3)
        // =====================================================
        
        // Repository สำหรับ SYS_NotifyTarget table
        services.AddScoped<INotifyTargetRepository, NotifyTargetRepository>();
        
        // Service สำหรับ parse update command (#UPD_TARGETCODE)
        services.AddScoped<IMessageParserService, MessageParserService>();
        
        // Service สำหรับประมวลผล GroupID update
        services.AddScoped<INotifyTargetUpdateService, NotifyTargetUpdateService>();

        return services;
    }

    /// <summary>
    /// กำหนดค่า Dapper Type Mapping เพื่อรองรับ [Column] attribute
    /// เรียกใช้ครั้งเดียวตอน startup
    /// </summary>
    private static void ConfigureDapperTypeMapping()
    {
        // Register NotifyConfig type mapper
        Dapper.SqlMapper.SetTypeMap(
            typeof(NotifyConfig),
            new DapperColumnAttributeTypeMapper(typeof(NotifyConfig))
        );
    }
}
