using MongoDB.Driver;
using WMS.Framework.Base;
using WMS.Framework.Interfaces;

namespace WMS.Framework.Data.NoSql;

/// <summary>
/// MongoDB implementation of Unit of Work.
/// การ implement Unit of Work สำหรับ MongoDB
/// </summary>
public class MongoUnitOfWork : IUnitOfWork
{
    private readonly IMongoDatabase _database;
    private readonly Dictionary<Type, object> _repositories;
    private IClientSessionHandle? _session;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of MongoUnitOfWork.
    /// สร้าง MongoUnitOfWork ใหม่
    /// </summary>
    public MongoUnitOfWork(IMongoDatabase database)
    {
        _database = database ?? throw new ArgumentNullException(nameof(database));
        _repositories = new Dictionary<Type, object>();
    }

    /// <summary>
    /// Gets a repository for the specified entity type.
    /// ดึง Repository สำหรับ Entity ชนิดที่ระบุ
    /// </summary>
    public IGenericRepository<T> Repository<T>() where T : class, IEntity
    {
        var type = typeof(T);

        // สร้าง Repository ใหม่ถ้ายังไม่มีใน Cache
        if (!_repositories.ContainsKey(type))
        {
            var collectionName = GetCollectionName<T>();
            var repositoryInstance = new MongoRepository<T>(_database, collectionName);
            _repositories.Add(type, repositoryInstance);
        }

        return (IGenericRepository<T>)_repositories[type];
    }

    /// <summary>
    /// Gets the MongoDB collection name for the entity type.
    /// ดึงชื่อ Collection ของ MongoDB สำหรับ Entity
    /// </summary>
    private string GetCollectionName<T>()
    {
        // ใช้ชื่อ Type พหูพจน์เป็นค่าเริ่มต้น (เช่น Product -> products)
        return typeof(T).Name.ToLower() + "s";
    }

    /// <summary>
    /// MongoDB doesn't require explicit save changes.
    /// MongoDB ไม่ต้องการการบันทึกการเปลี่ยนแปลงอย่างชัดเจน
    /// </summary>
    /// <returns>Always returns 0 / คืนค่า 0 เสมอ</returns>
    public Task<int> SaveChangesAsync()
    {
        // MongoDB บันทึกการเปลี่ยนแปลงทันทีที่เรียก Insert/Update/Delete
        return Task.FromResult(0);
    }

    /// <summary>
    /// Begins a new transaction.
    /// เริ่มต้น Transaction ใหม่
    /// </summary>
    public async Task BeginTransactionAsync()
    {
        if (_session != null)
        {
            throw new InvalidOperationException("A transaction is already in progress.");
        }

        var client = _database.Client;
        _session = await client.StartSessionAsync();
        _session.StartTransaction();
    }

    /// <summary>
    /// Commits the current transaction.
    /// ยืนยันการทำงาน Transaction ปัจจุบัน
    /// </summary>
    public async Task CommitTransactionAsync()
    {
        if (_session == null)
        {
            throw new InvalidOperationException("No transaction is in progress.");
        }

        try
        {
            await _session.CommitTransactionAsync();
        }
        catch
        {
            // ถ้า Commit ล้มเหลว ให้ Rollback
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            // ทำความสะอาด Session
            _session?.Dispose();
            _session = null;
        }
    }

    /// <summary>
    /// Rolls back the current transaction.
    /// ยกเลิกการทำงาน Transaction ปัจจุบัน
    /// </summary>
    public async Task RollbackTransactionAsync()
    {
        if (_session == null)
        {
            throw new InvalidOperationException("No transaction is in progress.");
        }

        try
        {
            await _session.AbortTransactionAsync();
        }
        finally
        {
            // ทำความสะอาด Session
            _session?.Dispose();
            _session = null;
        }
    }

    /// <summary>
    /// MongoDB doesn't track changes like EF Core.
    /// MongoDB ไม่ติดตามการเปลี่ยนแปลงเหมือน EF Core
    /// </summary>
    /// <returns>Always returns false / คืนค่า false เสมอ</returns>
    public bool HasChanges()
    {
        // MongoDB ไม่มี Change Tracking
        return false;
    }

    /// <summary>
    /// MongoDB doesn't support discarding changes.
    /// MongoDB ไม่รองรับการยกเลิกการเปลี่ยนแปลง
    /// </summary>
    public void DiscardChanges()
    {
        // MongoDB ไม่มี Change Tracking ดังนั้นไม่ต้องทำอะไร
    }

    /// <summary>
    /// MongoDB doesn't support raw SQL commands.
    /// MongoDB ไม่รองรับคำสั่ง SQL แบบ Raw
    /// </summary>
    public Task<int> ExecuteSqlRawAsync(string sql, params object[] parameters)
    {
        throw new NotSupportedException("SQL commands are not supported for MongoDB.");
    }

    /// <summary>
    /// MongoDB doesn't support stored procedures.
    /// MongoDB ไม่รองรับ Stored Procedures
    /// </summary>
    public Task<int> ExecuteStoredProcedureAsync(string procedureName, params object[] parameters)
    {
        throw new NotSupportedException("Stored procedures are not supported for MongoDB.");
    }

    /// <summary>
    /// Disposes the Unit of Work and releases resources.
    /// ทำลาย Unit of Work และปล่อย Resource
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Disposes the Unit of Work with option to dispose managed resources.
    /// ทำลาย Unit of Work พร้อมตัวเลือกในการปล่อย Managed Resource
    /// </summary>
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // ปล่อย Managed Resources
                _session?.Dispose();
            }

            _disposed = true;
        }
    }
}
