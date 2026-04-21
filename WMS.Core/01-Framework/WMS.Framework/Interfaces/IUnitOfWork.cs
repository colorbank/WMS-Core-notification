using WMS.Framework.Base;

namespace WMS.Framework.Interfaces;

/// <summary>
/// Unit of Work interface for managing transactions and coordinating repository operations.
/// อินเทอร์เฟซ Unit of Work สำหรับจัดการ Transaction และประสานงาน Repository
/// </summary>
public interface IUnitOfWork : IDisposable
{
    // Repository Access / การเข้าถึง Repository
    
    /// <summary>
    /// Gets a repository for the specified entity type.
    /// ดึง Repository สำหรับ Entity ชนิดที่ระบุ
    /// </summary>
    IGenericRepository<T> Repository<T>() where T : class, IEntity;

    // Transaction Management / การจัดการ Transaction
    
    /// <summary>
    /// Saves all changes to the database.
    /// บันทึกการเปลี่ยนแปลงทั้งหมดลงฐานข้อมูล
    /// </summary>
    /// <returns>Number of affected records / จำนวนรายการที่ได้รับผลกระทบ</returns>
    Task<int> SaveChangesAsync();
    
    /// <summary>
    /// Begins a new transaction.
    /// เริ่มต้น Transaction ใหม่
    /// </summary>
    Task BeginTransactionAsync();
    
    /// <summary>
    /// Commits the current transaction.
    /// ยืนยันการทำงาน Transaction ปัจจุบัน
    /// </summary>
    Task CommitTransactionAsync();
    
    /// <summary>
    /// Rolls back the current transaction.
    /// ยกเลิกการทำงาน Transaction ปัจจุบัน
    /// </summary>
    Task RollbackTransactionAsync();

    // State Management / การจัดการสถานะ
    
    /// <summary>
    /// Checks if there are any unsaved changes.
    /// ตรวจสอบว่ามีการเปลี่ยนแปลงที่ยังไม่ได้บันทึกหรือไม่
    /// </summary>
    bool HasChanges();
    
    /// <summary>
    /// Discards all unsaved changes.
    /// ยกเลิกการเปลี่ยนแปลงทั้งหมดที่ยังไม่ได้บันทึก
    /// </summary>
    void DiscardChanges();

    // Batch Operations / การทำงานแบบกลุ่ม
    
    /// <summary>
    /// Executes raw SQL query.
    /// ประมวลผล SQL แบบ Raw
    /// </summary>
    Task<int> ExecuteSqlRawAsync(string sql, params object[] parameters);
    
    /// <summary>
    /// Executes stored procedure.
    /// ประมวลผล Stored Procedure
    /// </summary>
    Task<int> ExecuteStoredProcedureAsync(string procedureName, params object[] parameters);
}

/// <summary>
/// Factory interface for creating Unit of Work instances.
/// อินเทอร์เฟซ Factory สำหรับสร้าง Unit of Work
/// </summary>
public interface IUnitOfWorkFactory
{
    /// <summary>
    /// Creates a new Unit of Work instance.
    /// สร้าง Unit of Work ใหม่
    /// </summary>
    IUnitOfWork CreateUnitOfWork();
}
