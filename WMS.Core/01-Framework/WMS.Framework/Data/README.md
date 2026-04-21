# Database Connection Management - WMS Framework

## Overview
ระบบจัดการการเชื่อมต่อฐานข้อมูลแบบ centralized สำหรับ WMS.Core project ที่รองรับหลาย database providers พร้อม features ครบถ้วน

## Features
- ? รองรับหลาย Database Providers (SQL Server, PostgreSQL)
- ? Factory Pattern สำหรับสร้าง Connection
- ? Unit of Work Pattern สำหรับจัดการ Transaction
- ? Dapper Integration พร้อม Extension Methods
- ? Automatic Retry Policy ด้วย Polly
- ? Health Check Integration
- ? Configuration-based Setup

---

## Supported Database Providers

| Provider | Status | Package |
|----------|--------|---------|
| SQL Server | ? Supported | `Microsoft.Data.SqlClient` |
| PostgreSQL | ? Supported | `Npgsql` |
| MongoDB | ? Future | `MongoDB.Driver` |

---

## Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "Dbconnection": "Data Source=localhost;Initial Catalog=LPWMS;User ID=sa;Password=YourPassword;TrustServerCertificate=True;",
    "DbProvider": "SqlServer",
    "MaxRetryCount": 3,
    "RetryDelaySeconds": 2,
    "CommandTimeoutSeconds": 30
  }
}
```

### Configuration Options

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Dbconnection` | string | - | Connection string สำหรับฐานข้อมูล |
| `DbProvider` | string | `SqlServer` | ประเภทของ database (`SqlServer`, `PostgreSql`) |
| `MaxRetryCount` | int | `3` | จำนวนครั้งที่ retry เมื่อเกิด error |
| `RetryDelaySeconds` | int | `2` | ระยะเวลา delay ระหว่างการ retry (วินาที) |
| `CommandTimeoutSeconds` | int | `30` | Command timeout (วินาที) |

---

## Service Registration

### Program.cs (Minimal API / ASP.NET Core 8)
```csharp
using WMS.Framework.Data.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Register DbConnectionFactory
builder.Services.AddDbConnectionFactory(builder.Configuration);

var app = builder.Build();
app.Run();
```

### Custom Configuration
```csharp
builder.Services.AddDbConnectionFactory(options =>
{
    options.ConnectionString = "Your connection string";
    options.ProviderType = DbProviderType.PostgreSql;
    options.MaxRetryCount = 5;
    options.RetryDelaySeconds = 3;
    options.CommandTimeoutSeconds = 60;
});
```

---

## Usage Examples

### 1. Simple Query (Recommended)
```csharp
public class WmsConfigService : IWmsConfigService
{
    private readonly IDbConnectionFactory _connectionFactory;

    public WmsConfigService(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<WmsConfigModel>> GetAllAsync()
    {
        const string sql = "SELECT * FROM MAS_WMS_Config WHERE IsDeleted = 0";
        return await _connectionFactory.QueryAsync<WmsConfigModel>(sql);
    }

    public async Task<WmsConfigModel?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM MAS_WMS_Config WHERE MAS_WMS_ConfigID = @Id";
        return await _connectionFactory.QueryFirstOrDefaultAsync<WmsConfigModel>(sql, new { Id = id });
    }
}
```

### 2. Insert/Update/Delete
```csharp
public async Task<int> CreateAsync(WmsConfigModel model)
{
    const string sql = @"
        INSERT INTO MAS_WMS_Config (Name, Value) 
        VALUES (@Name, @Value);
        SELECT CAST(SCOPE_IDENTITY() AS INT);";
    
    return await _connectionFactory.ExecuteScalarAsync<int>(sql, model) ?? 0;
}

public async Task<bool> UpdateAsync(WmsConfigModel model)
{
    const string sql = "UPDATE MAS_WMS_Config SET Name = @Name WHERE Id = @Id";
    var rowsAffected = await _connectionFactory.ExecuteAsync(sql, model);
    return rowsAffected > 0;
}

public async Task<bool> DeleteAsync(int id)
{
    const string sql = "DELETE FROM MAS_WMS_Config WHERE Id = @Id";
    var rowsAffected = await _connectionFactory.ExecuteAsync(sql, new { Id = id });
    return rowsAffected > 0;
}
```

### 3. Transaction (Unit of Work)
```csharp
public async Task<bool> TransferItemsAsync(TransferModel model)
{
    using var uow = _connectionFactory.BeginTransaction();
    
    try
    {
        // Insert to LocationOut
        const string sqlOut = "INSERT INTO LocationOut (ItemId, Quantity) VALUES (@ItemId, @Quantity)";
        await uow.ExecuteAsync(sqlOut, model);

        // Insert to LocationIn
        const string sqlIn = "INSERT INTO LocationIn (ItemId, Quantity) VALUES (@ItemId, @Quantity)";
        await uow.ExecuteAsync(sqlIn, model);

        // Update Inventory
        const string sqlUpdate = "UPDATE Inventory SET Quantity = Quantity - @Quantity WHERE ItemId = @ItemId";
        await uow.ExecuteAsync(sqlUpdate, model);

        await uow.CommitAsync();
        return true;
    }
    catch
    {
        await uow.RollbackAsync();
        throw;
    }
}
```

### 4. Manual Connection (Advanced)
```csharp
public async Task<T> CustomQueryAsync()
{
    using var connection = _connectionFactory.CreateConnection();
    
    // Custom Dapper operations
    connection.Open();
    var result = await connection.QueryFirstAsync<T>("SELECT ...");
    
    return result;
}
```

### 5. Multiple Queries in Transaction
```csharp
public async Task<ComplexResult> ProcessOrderAsync(OrderModel order)
{
    using var uow = _connectionFactory.BeginTransaction();
    
    try
    {
        var orderId = await uow.ExecuteScalarAsync<int>(
            "INSERT INTO Orders (CustomerName) VALUES (@Name); SELECT SCOPE_IDENTITY();",
            order
        );

        var orderItems = await uow.QueryAsync<OrderItem>(
            "INSERT INTO OrderItems (OrderId, ProductId, Qty) VALUES (@OrderId, @ProductId, @Qty); SELECT * FROM OrderItems WHERE OrderId = @OrderId;",
            new { OrderId = orderId, order.ProductId, order.Qty }
        );

        await uow.CommitAsync();
        
        return new ComplexResult { OrderId = orderId, Items = orderItems };
    }
    catch (Exception ex)
    {
        await uow.RollbackAsync();
        throw new ApplicationException("Order processing failed", ex);
    }
}
```

---

## Health Check

### Enable Health Check Endpoint
```csharp
var app = builder.Build();

app.MapHealthChecks("/health");
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.Run();
```

### Test Health Check
```bash
curl http://localhost:5000/health
# Response: Healthy

curl http://localhost:5000/health/ready
# Response: Healthy (if database is connected)
```

---

## Extension Methods

### IUnitOfWork Extensions
```csharp
// Query
var items = await uow.QueryAsync<Item>("SELECT * FROM Items");

// Query Single
var item = await uow.QueryFirstOrDefaultAsync<Item>("SELECT * FROM Items WHERE Id = @Id", new { Id = 1 });

// Execute
var rows = await uow.ExecuteAsync("UPDATE Items SET Name = @Name WHERE Id = @Id", item);

// Scalar
var count = await uow.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Items");

// Stored Procedure
var results = await uow.ExecuteStoredProcedureAsync<Result>("sp_GetReport", new { Year = 2024 });
```

---

## Retry Policy

ระบบจะ retry อัตโนมัติเมื่อเกิด transient errors:
- Timeout exceptions
- Network errors
- Deadlock errors

### Retry Behavior
```
Attempt 1: Execute
  ? (Fail - Timeout)
Wait 2 seconds
  ?
Attempt 2: Execute
  ? (Fail - Network)
Wait 4 seconds (exponential backoff)
  ?
Attempt 3: Execute
  ? (Success)
Return Result
```

---

## Best Practices

### ? DO
- ใช้ `IDbConnectionFactory` สำหรับ simple queries
- ใช้ `IUnitOfWork` เมื่อต้องการ transaction
- ใช้ parameterized queries เสมอ (ป้องกัน SQL Injection)
- Dispose connection/unit of work ด้วย `using` statement
- ใช้ async methods ทุกครั้ง

### ? DON'T
- อย่าสร้าง connection เอง (`new SqlConnection()`)
- อย่า hardcode connection string ในโค้ด
- อย่า forget to commit transaction
- อย่าใช้ string concatenation สำหรับสร้าง SQL

---

## Migration Guide

### Before (Old Code)
```csharp
public class WmsConfigService : IWmsConfigService
{
    private readonly string _connectionString;

    public WmsConfigService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Dbconnection") 
            ?? "Data Source=...;";
    }

    public async Task<IEnumerable<WmsConfigModel>> GetAllAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        return await connection.QueryAsync<WmsConfigModel>("SELECT ...");
    }
}
```

### After (New Code)
```csharp
public class WmsConfigService : IWmsConfigService
{
    private readonly IDbConnectionFactory _connectionFactory;

    public WmsConfigService(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<WmsConfigModel>> GetAllAsync()
    {
        return await _connectionFactory.QueryAsync<WmsConfigModel>("SELECT ...");
    }
}
```

### Benefits
- ? ลดโค้ดซ้ำซ้อน (no `using var connection`)
- ? Automatic retry policy
- ? รองรับหลาย database providers
- ? ง่ายต่อการทดสอบ (mock `IDbConnectionFactory`)
- ? Centralized configuration

---

## Troubleshooting

### Problem: Connection Timeout
**Solution**: เพิ่ม `CommandTimeoutSeconds` ใน appsettings.json

### Problem: Retry ไม่ทำงาน
**Solution**: ตรวจสอบว่า exception เป็น transient error หรือไม่

### Problem: Transaction ไม่ commit
**Solution**: อย่าลืมเรียก `await uow.CommitAsync()`

---

## Architecture

```
???????????????????????????????????????????????????????????
?                    Service Layer                         ?
?  (WmsConfigService, OrderService, etc.)                 ?
???????????????????????????????????????????????????????????
                     ? Inject IDbConnectionFactory
                     ?
???????????????????????????????????????????????????????????
?              IDbConnectionFactory                        ?
?  • QueryAsync<T>()                                       ?
?  • ExecuteAsync()                                        ?
?  • BeginTransaction()                                    ?
???????????????????????????????????????????????????????????
                     ?
         ?????????????????????????
         ?                       ?
???????????????????    ???????????????????
? SqlServer       ?    ? PostgreSQL      ?
? Provider        ?    ? Provider        ?
???????????????????    ???????????????????
```

---

## Future Enhancements
- [ ] MongoDB support
- [ ] Read/Write connection splitting
- [ ] Connection pooling metrics
- [ ] Query performance logging
- [ ] Cache integration

---

## Support
สำหรับข้อสงสัยหรือปัญหา กรุณาติดต่อ WMS Development Team
