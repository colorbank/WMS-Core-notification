using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Diagnostics;
using WMS.API.BackgroundServices;
using WMS.API.Extensions;
using WMS.Business.Extensions;
using WMS.Framework.Data.Extensions;
using WMS.Framework.Extensions;
using WMS.Model.Context;

// ========================================
// กำหนด Serilog Configuration
// ========================================
// สร้าง Logs folder ก่อนเริ่มการทำงาน
var logsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
if (!Directory.Exists(logsDirectory))
{
    Directory.CreateDirectory(logsDirectory);
}

var logPath = Path.Combine(logsDirectory, "wms-api-log-.txt");

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File(
        path: logPath,
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("Starting WMS API with LINE Notification support");

    var builder = WebApplication.CreateBuilder(args);

    // ========================================
    // 1. Configuration
    // ========================================
    var configuration = builder.Configuration;
    var connectionString = configuration.GetConnectionString("SqlConnection");

    // ========================================
    // 2. Add Serilog
    // ========================================
    builder.Host.UseSerilog();

    // ========================================
    // 3. Add DbContext (SQL Server)
    // ========================================
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString,
            sqlOptions => sqlOptions.MigrationsAssembly("WMS.Model")));

    // ========================================
    // 3.1 Add Database Services (IDbConnectionFactory)
    // ========================================
    // Phase 3 Fix: Register IDbConnectionFactory สำหรับ NotifyConfigService
    builder.Services.AddDbConnectionFactory(configuration);

    // ========================================
    // 4. Add Business Services (AutoMapper, Validators, Services)
    // ========================================
    builder.Services.AddBusinessServices();

    // ========================================
    // 5. Add LINE Notification Services
    // ========================================
    builder.Services.AddLineNotification(builder.Configuration);

    // ========================================
    // 5.1 Add Memory Cache (สำหรับ Image Proxy)
    // ========================================
    builder.Services.AddMemoryCache(options =>
    {
        // กำหนดค่า size limit = 100 MB
        options.SizeLimit = 100 * 1024 * 1024;
    });

    // ========================================
    // 5.2 Add LINE Notification Repository & Background Service
    // ========================================
    // Register NotifyOutboxRepository
    builder.Services.AddScoped<WMS.Framework.Interfaces.Notification.INotifyOutboxRepository, 
        WMS.Business.Repositories.Notification.NotifyOutboxRepository>();

    // Register HttpClient with Polly for Background Service
    builder.Services.AddLineNotificationHttpClient(builder.Configuration);

    // Register Background Service for LINE Notification Queue Processing
    builder.Services.AddHostedService<WMS.Business.Services.BackgroundServices.LineNotificationProcessorService>();

    // ========================================
    // 6. Register Background Service (Temp File Cleanup)
    // ========================================
    builder.Services.AddHostedService<TempFileCleanupService>();

    // ========================================
    // 7. Add Controllers
    // ========================================
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        });

    // ========================================
    // 8. Add API Versioning
    // ========================================
    builder.Services.AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
        options.ApiVersionReader = ApiVersionReader.Combine(
            new UrlSegmentApiVersionReader(),
            new HeaderApiVersionReader("X-Api-Version"));
    }).AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });

    // ========================================
    // 9. Add Swagger/OpenAPI
    // ========================================
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
        {
            Title = "WMS Enterprise API",
            Version = "v1",
            Description = "Warehouse Management System RESTful API with LINE Notification\n\n" +
                         "Authentication: All LINE Notification endpoints require 'X-API-Key' header.\n" +
                         "Get your API Key from SYS_NogifyConfig.confTokenKey",
            Contact = new Microsoft.OpenApi.Models.OpenApiContact
            {
                Name = "WMS Team",
                Email = "support@wms.com"
            }
        });

        // ? แก้ไข API Key Security Definition ให้ใช้ X-API-Key
        c.AddSecurityDefinition("ApiKey", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Description = "API Key authentication using 'X-API-Key' header. Example: X-API-Key: YOUR_API_KEY_HERE",
            Name = "X-API-Key",  // ? เปลี่ยนจาก X-API-Token
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Scheme = "ApiKeyScheme"
        });

        c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "ApiKey"
                    },
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header
                },
                new List<string>()
            }
        });
    });

    // ========================================
    // 10. Add CORS
    // ========================================
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    // ========================================
    // 11. Build App
    // ========================================
    var app = builder.Build();

    // ========================================
    // 12. Configure HTTP Pipeline
    // ========================================

    // Global Exception Handler (ง่ายสุด)
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            var error = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
            if (error != null)
            {
                var ex = error.Error;
                Log.Error(ex, "Unhandled exception occurred");

                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Internal Server Error",
                    message = app.Environment.IsDevelopment() ? ex.Message : "An error occurred processing your request",
                    timestamp = DateTime.UtcNow
                });
            }
        });
    });

    // Serilog Request Logging
    app.UseSerilogRequestLogging();

    // ? CRITICAL FIX: เพิ่ม Static Files Middleware
    app.UseStaticFiles();

    // Swagger - เปลี่ยน RoutePrefix เพื่อไม่ conflict กับ root
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "WMS API v1");
        // ? เปลี่ยนจาก string.Empty เป็น "swagger"
        c.RoutePrefix = app.Environment.IsDevelopment() ? string.Empty : "swagger";
    });

    app.UseHttpsRedirection();

    // CORS
    app.UseCors("AllowAll");

    // LINE API Key Middleware (หลัง CORS, ก่อน Authorization)
    app.UseLineApiKeyAuthentication();

    app.UseAuthorization();

    // ? เพิ่ม Default Root Endpoint
    app.MapGet("/", () => Results.Ok(new
    {
        service = "WMS Enterprise API",
        version = "1.0.0",
        environment = app.Environment.EnvironmentName,
        status = "running",
        timestamp = DateTime.UtcNow,
        endpoints = new
        {
            swagger = "/swagger",
            health = "/health",
            api = "/api/v1"
        }
    }))
    .WithName("Root")
    .WithTags("System")
    .Produces<object>(StatusCodes.Status200OK);

    // ? เพิ่ม Health Check Endpoint
    app.MapGet("/health", () => Results.Ok(new
    {
        status = "healthy",
        service = "WMS Enterprise API",
        timestamp = DateTime.UtcNow,
        uptime = DateTime.UtcNow - Process.GetCurrentProcess().StartTime.ToUniversalTime()
    }))
    .WithName("HealthCheck")
    .WithTags("System")
    .Produces<object>(StatusCodes.Status200OK);

    // ? เพิ่ม Database Config Health Check
    app.MapGet("/health/config", async (WMS.Business.Services.LineNotification.Interfaces.INotifyConfigService configService) =>
    {
        try
        {
            var config = await configService.GetConfigAsync();
            return Results.Ok(new
            {
                status = "healthy",
                message = "Configuration loaded successfully from database",
                tokenKeyPreview = config.TokenKey?.Substring(0, Math.Min(20, config.TokenKey.Length)) + "...",
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            return Results.Json(new
            {
                status = "unhealthy",
                error = ex.GetType().Name,
                message = ex.Message,
                stackTrace = ex.StackTrace,
                timestamp = DateTime.UtcNow
            }, statusCode: 500);
        }
    })
    .WithName("ConfigHealthCheck")
    .WithTags("System")
    .Produces<object>(StatusCodes.Status200OK)
    .Produces<object>(StatusCodes.Status500InternalServerError);

    app.MapControllers();

    // ========================================
    // 13. Run
    // ========================================
    Log.Information("WMS API is ready to accept requests");
    Log.Information("Environment: {Environment}", app.Environment.EnvironmentName);
    Log.Information("Swagger UI: {SwaggerUrl}", app.Environment.IsDevelopment() ? "/" : "/swagger");
    
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Make Program class accessible for integration tests
public partial class Program { }
