using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WMS.Model.Context;

namespace WMS.IntegrationTests.Fixtures;

/// <summary>
/// Custom WebApplicationFactory for Integration Tests
/// ใช้สำหรับสร้าง test server พร้อม InMemory Database
/// Note: Product และ Category seed data ถูกลบออกแล้ว
/// </summary>
public class WebAppFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove existing DbContext
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add InMemory Database for testing
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase("InMemoryDbForTesting");
            });

            // Build service provider
            var sp = services.BuildServiceProvider();

            // Create scope and initialize database
            using var scope = sp.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<ApplicationDbContext>();

            // Ensure database is created
            db.Database.EnsureCreated();

            // Note: Product และ Category seed data ถูกลบออกแล้ว
            // เก็บ method นี้ไว้เผื่อเพิ่ม test data อื่นในอนาคต
        });
    }
}
