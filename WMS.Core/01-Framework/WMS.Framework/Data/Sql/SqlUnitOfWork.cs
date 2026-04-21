using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Infrastructure;
using WMS.Framework.Base;
using WMS.Framework.Interfaces;

namespace WMS.Framework.Data.Sql;

/// <summary>
/// SQL database implementation of Unit of Work using Entity Framework Core.
/// การ implement Unit of Work สำหรับฐานข้อมูล SQL โดยใช้ Entity Framework Core
/// </summary>
public class SqlUnitOfWork : IUnitOfWork
{
    private readonly DbContext _context;
    private readonly Dictionary<Type, object> _repositories;
    private IDbContextTransaction? _transaction;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of SqlUnitOfWork.
    /// สร้าง SqlUnitOfWork ใหม่
    /// </summary>
    public SqlUnitOfWork(DbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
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
            var repositoryInstance = new SqlRepository<T>(_context);
            _repositories.Add(type, repositoryInstance);
        }

        return (IGenericRepository<T>)_repositories[type];
    }

    /// <summary>
    /// Saves all changes to the database.
    /// บันทึกการเปลี่ยนแปลงทั้งหมดลงฐานข้อมูล
    /// </summary>
    public async Task<int> SaveChangesAsync()
    {
        try
        {
            return await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            // จัดการข้อผิดพลาดเมื่อมีการแก้ไขข้อมูลพร้อมกัน (Concurrency Conflict)
            throw new InvalidOperationException(
                "A concurrency conflict occurred while saving changes. " +
                "The entity may have been modified or deleted by another user.", 
                ex);
        }
        catch (DbUpdateException ex)
        {
            // จัดการข้อผิดพลาดทั่วไปในการบันทึกข้อมูล
            throw new InvalidOperationException(
                "An error occurred while saving changes to the database. " +
                "See inner exception for details.", 
                ex);
        }
    }

    /// <summary>
    /// Begins a new transaction.
    /// เริ่มต้น Transaction ใหม่
    /// </summary>
    public async Task BeginTransactionAsync()
    {
        if (_transaction != null)
        {
            throw new InvalidOperationException("A transaction is already in progress.");
        }

        _transaction = await _context.Database.BeginTransactionAsync();
    }

    /// <summary>
    /// Commits the current transaction.
    /// ยืนยันการทำงาน Transaction ปัจจุบัน
    /// </summary>
    public async Task CommitTransactionAsync()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("No transaction is in progress.");
        }

        try
        {
            await _transaction.CommitAsync();
        }
        catch
        {
            // ถ้า Commit ล้มเหลว ให้ Rollback
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            // ทำความสะอาด Transaction
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    /// <summary>
    /// Rolls back the current transaction.
    /// ยกเลิกการทำงาน Transaction ปัจจุบัน
    /// </summary>
    public async Task RollbackTransactionAsync()
    {
        if (_transaction == null)
        {
            throw new InvalidOperationException("No transaction is in progress.");
        }

        try
        {
            await _transaction.RollbackAsync();
        }
        finally
        {
            // ทำความสะอาด Transaction
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    /// <summary>
    /// Checks if there are any unsaved changes.
    /// ตรวจสอบว่ามีการเปลี่ยนแปลงที่ยังไม่ได้บันทึกหรือไม่
    /// </summary>
    public bool HasChanges()
    {
        return _context.ChangeTracker.HasChanges();
    }

    /// <summary>
    /// Discards all unsaved changes.
    /// ยกเลิกการเปลี่ยนแปลงทั้งหมดที่ยังไม่ได้บันทึก
    /// </summary>
    public void DiscardChanges()
    {
        foreach (var entry in _context.ChangeTracker.Entries())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    // Entity ใหม่ให้ Detach ออก
                    entry.State = EntityState.Detached;
                    break;
                case EntityState.Modified:
                case EntityState.Deleted:
                    // Entity ที่แก้ไขหรือลบให้ Reload ค่าเดิม
                    entry.Reload();
                    break;
            }
        }
    }

    /// <summary>
    /// Executes raw SQL query.
    /// ประมวลผล SQL แบบ Raw
    /// </summary>
    public async Task<int> ExecuteSqlRawAsync(string sql, params object[] parameters)
    {
        if (string.IsNullOrWhiteSpace(sql))
            throw new ArgumentNullException(nameof(sql));

        return await _context.Database.ExecuteSqlRawAsync(sql, parameters);
    }

    /// <summary>
    /// Executes stored procedure.
    /// ประมวลผล Stored Procedure
    /// </summary>
    public async Task<int> ExecuteStoredProcedureAsync(string procedureName, params object[] parameters)
    {
        if (string.IsNullOrWhiteSpace(procedureName))
            throw new ArgumentNullException(nameof(procedureName));

        var sql = $"EXEC {procedureName}";
        return await ExecuteSqlRawAsync(sql, parameters);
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
                _transaction?.Dispose();
                _context?.Dispose();
            }

            _disposed = true;
        }
    }
}
