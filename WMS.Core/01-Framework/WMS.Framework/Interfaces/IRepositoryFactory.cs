using WMS.Framework.Base;

namespace WMS.Framework.Interfaces;

/// <summary>
/// Factory interface for creating repository instances.
/// อินเทอร์เฟซ Factory สำหรับสร้าง Repository
/// </summary>
public interface IRepositoryFactory
{
    /// <summary>
    /// Creates a repository for the specified entity type.
    /// สร้าง Repository สำหรับ Entity ชนิดที่ระบุ
    /// </summary>
    /// <typeparam name="T">Entity type / ชนิดของ Entity</typeparam>
    /// <returns>Repository instance / Repository ที่สร้างขึ้น</returns>
    IGenericRepository<T> CreateRepository<T>() where T : class, IEntity;

    /// <summary>
    /// Gets the configured database type.
    /// ดึงชนิดของฐานข้อมูลที่ตั้งค่าไว้
    /// </summary>
    /// <returns>Database type / ชนิดของฐานข้อมูล</returns>
    Enums.DatabaseType GetDatabaseType();
}
