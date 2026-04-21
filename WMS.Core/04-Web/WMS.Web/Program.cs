using Microsoft.EntityFrameworkCore;
using WMS.Business.Extensions;
using WMS.Model.Context;

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// 1. เพิ่ม Services เข้า DI Container
// =====================================================

// เพิ่ม MVC Controllers และ Views
builder.Services.AddControllersWithViews();

// =====================================================
// 2. Configure Database Context (SQL Server)
// =====================================================
var connectionString = builder.Configuration.GetConnectionString("SqlConnection") 
    ?? throw new InvalidOperationException("Connection string 'SqlConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// =====================================================
// 3. Register Business Services (จาก WMS.Business)
// =====================================================
// Extension method จาก ServiceCollectionExtensions.cs
// จะ register: ProductService, CategoryService, AutoMapper, FluentValidation
builder.Services.AddBusinessServices();

// =====================================================
// 4. เพิ่ม Memory Cache (สำหรับ caching data)
// =====================================================
builder.Services.AddMemoryCache();

// =====================================================
// 5. เพิ่ม Session Support (ถ้าต้องการ)
// =====================================================
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// =====================================================
// 6. Configure HTTP Request Pipeline (Middleware)
// =====================================================

// ใช้ Exception Handler สำหรับ Production
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Redirect HTTP -> HTTPS
app.UseHttpsRedirection();

// เปิดใช้งาน Static Files (CSS, JS, Images)
app.UseStaticFiles();

// เปิดใช้งาน Routing
app.UseRouting();

// เปิดใช้งาน Session (ถ้ามี)
app.UseSession();

// เปิดใช้งาน Authorization
app.UseAuthorization();

// =====================================================
// 7. กำหนด Default Route Pattern
// =====================================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// =====================================================
// 8. เริ่มต้น Application
// =====================================================
app.Run();
