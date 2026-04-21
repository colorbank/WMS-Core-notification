using System.Linq.Expressions;
using WMS.Framework.Base;

namespace WMS.Framework.Interfaces;

/// <summary>
/// Generic repository interface for CRUD operations on entities.
/// อินเทอร์เฟซ Repository แบบ Generic สำหรับการทำงาน CRUD กับ Entity
/// </summary>
/// <typeparam name="T">The entity type that implements IEntity. / ชนิดของ Entity ที่ implement IEntity</typeparam>
public interface IGenericRepository<T> where T : class, IEntity
{
    // Query Operations / การดึงข้อมูล
    
    /// <summary>
    /// Gets an entity by its identifier.
    /// ดึง Entity ตาม ID
    /// </summary>
    Task<T?> GetByIdAsync<TId>(TId id);
    
    /// <summary>
    /// Gets all entities.
    /// ดึง Entity ทั้งหมด
    /// </summary>
    /// <param name="includeDeleted">Include soft-deleted entities / รวม Entity ที่ถูก Soft Delete ด้วยหรือไม่</param>
    Task<IEnumerable<T>> GetAllAsync(bool includeDeleted = false);
    
    /// <summary>
    /// Finds entities that match the predicate.
    /// ค้นหา Entity ที่ตรงกับเงื่อนไข
    /// </summary>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, bool includeDeleted = false);
    
    /// <summary>
    /// Gets a single entity or null.
    /// ดึง Entity เดียวหรือ null
    /// </summary>
    Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate);
    
    /// <summary>
    /// Gets the first entity or null.
    /// ดึง Entity แรกหรือ null
    /// </summary>
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

    // Pagination / การแบ่งหน้า
    
    /// <summary>
    /// Gets a page of entities.
    /// ดึงข้อมูลแบบแบ่งหน้า
    /// </summary>
    /// <param name="pageIndex">Page number (1-based) / หมายเลขหน้า (เริ่มที่ 1)</param>
    /// <param name="pageSize">Number of items per page / จำนวนรายการต่อหน้า</param>
    /// <param name="predicate">Filter condition / เงื่อนไขการกรอง</param>
    /// <param name="orderBy">Ordering function / ฟังก์ชันการเรียงลำดับ</param>
    /// <param name="includeDeleted">Include soft-deleted entities / รวม Entity ที่ถูก Soft Delete</param>
    /// <returns>Items and total count / รายการและจำนวนทั้งหมด</returns>
    Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
        int pageIndex,
        int pageSize,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool includeDeleted = false);

    // Write Operations / การเขียนข้อมูล
    
    /// <summary>
    /// Adds a new entity.
    /// เพิ่ม Entity ใหม่
    /// </summary>
    Task<T> AddAsync(T entity);
    
    /// <summary>
    /// Adds multiple entities.
    /// เพิ่มหลาย Entity
    /// </summary>
    Task AddRangeAsync(IEnumerable<T> entities);
    
    /// <summary>
    /// Updates an existing entity.
    /// อัพเดท Entity ที่มีอยู่
    /// </summary>
    Task UpdateAsync(T entity);
    
    /// <summary>
    /// Updates multiple entities.
    /// อัพเดทหลาย Entity
    /// </summary>
    Task UpdateRangeAsync(IEnumerable<T> entities);
    
    /// <summary>
    /// Soft deletes an entity.
    /// ลบ Entity แบบ Soft Delete
    /// </summary>
    Task DeleteAsync(T entity);
    
    /// <summary>
    /// Soft deletes an entity by ID.
    /// ลบ Entity แบบ Soft Delete ตาม ID
    /// </summary>
    Task DeleteAsync<TId>(TId id);
    
    /// <summary>
    /// Permanently deletes an entity.
    /// ลบ Entity ถาวร
    /// </summary>
    Task HardDeleteAsync(T entity);
    
    /// <summary>
    /// Restores a soft-deleted entity.
    /// กู้คืน Entity ที่ถูก Soft Delete
    /// </summary>
    Task RestoreAsync(T entity);

    // Utility Operations / การทำงานเสริม
    
    /// <summary>
    /// Checks if any entity matches the predicate.
    /// ตรวจสอบว่ามี Entity ที่ตรงกับเงื่อนไขหรือไม่
    /// </summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    
    /// <summary>
    /// Counts entities matching the predicate.
    /// นับจำนวน Entity ที่ตรงกับเงื่อนไข
    /// </summary>
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, bool includeDeleted = false);
    
    /// <summary>
    /// Gets the maximum value.
    /// หาค่าสูงสุด
    /// </summary>
    Task<TResult?> MaxAsync<TResult>(Expression<Func<T, TResult>> selector);
    
    /// <summary>
    /// Gets the minimum value.
    /// หาค่าต่ำสุด
    /// </summary>
    Task<TResult?> MinAsync<TResult>(Expression<Func<T, TResult>> selector);

    // Specification Pattern / รูปแบบ Specification
    
    /// <summary>
    /// Finds entities using specification.
    /// ค้นหา Entity โดยใช้ Specification
    /// </summary>
    Task<IEnumerable<T>> FindAsync(ISpecification<T> specification);
    
    /// <summary>
    /// Gets first entity using specification.
    /// ดึง Entity แรกโดยใช้ Specification
    /// </summary>
    Task<T?> FirstOrDefaultAsync(ISpecification<T> specification);
    
    /// <summary>
    /// Counts entities using specification.
    /// นับจำนวน Entity โดยใช้ Specification
    /// </summary>
    Task<int> CountAsync(ISpecification<T> specification);
}
