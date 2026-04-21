using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WMS.Framework.Base;
using WMS.Framework.Interfaces;

namespace WMS.Framework.Data.Sql;

/// <summary>
/// SQL database implementation of the generic repository using Entity Framework Core.
/// การ implement Generic Repository สำหรับฐานข้อมูล SQL โดยใช้ Entity Framework Core
/// </summary>
public class SqlRepository<T> : IGenericRepository<T> where T : class, IEntity
{
    protected readonly DbContext _context;
    protected readonly DbSet<T> _dbSet;

    /// <summary>
    /// Initializes a new instance of SqlRepository.
    /// สร้าง SqlRepository ใหม่
    /// </summary>
    public SqlRepository(DbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = context.Set<T>();
    }

    /// <summary>
    /// Gets an entity by its identifier.
    /// ดึง Entity ตาม ID
    /// </summary>
    public virtual async Task<T?> GetByIdAsync<TId>(TId id)
    {
        if (id == null) throw new ArgumentNullException(nameof(id));
        return await _dbSet.FindAsync(id);
    }

    /// <summary>
    /// Gets all entities.
    /// ดึง Entity ทั้งหมด
    /// </summary>
    public virtual async Task<IEnumerable<T>> GetAllAsync(bool includeDeleted = false)
    {
        IQueryable<T> query = _dbSet;

        // กรอง Entity ที่ถูก Soft Delete ออก (ถ้าไม่ระบุให้รวม)
        if (!includeDeleted && typeof(T).IsAssignableTo(typeof(SqlEntityBase)))
        {
            query = query.Where(e => !((SqlEntityBase)(object)e).IsDeleted);
        }

        return await query.ToListAsync();
    }

    /// <summary>
    /// Finds entities that match the predicate.
    /// ค้นหา Entity ที่ตรงกับเงื่อนไข
    /// </summary>
    public virtual async Task<IEnumerable<T>> FindAsync(
        Expression<Func<T, bool>> predicate, 
        bool includeDeleted = false)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));

        IQueryable<T> query = _dbSet.Where(predicate);

        // กรอง Entity ที่ถูก Soft Delete ออก (ถ้าไม่ระบุให้รวม)
        if (!includeDeleted && typeof(T).IsAssignableTo(typeof(SqlEntityBase)))
        {
            query = query.Where(e => !((SqlEntityBase)(object)e).IsDeleted);
        }

        return await query.ToListAsync();
    }

    /// <summary>
    /// Gets a single entity or null.
    /// ดึง Entity เดียวหรือ null
    /// </summary>
    public virtual async Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));
        return await _dbSet.SingleOrDefaultAsync(predicate);
    }

    /// <summary>
    /// Gets the first entity or null.
    /// ดึง Entity แรกหรือ null
    /// </summary>
    public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));
        return await _dbSet.FirstOrDefaultAsync(predicate);
    }

    /// <summary>
    /// Gets a page of entities.
    /// ดึงข้อมูลแบบแบ่งหน้า
    /// </summary>
    public virtual async Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
        int pageIndex,
        int pageSize,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        bool includeDeleted = false)
    {
        // ตรวจสอบและปรับค่าที่ไม่ถูกต้อง
        if (pageIndex < 1) pageIndex = 1;
        if (pageSize < 1) pageSize = 10;

        IQueryable<T> query = _dbSet;

        // กรอง Entity ที่ถูก Soft Delete ออก
        if (!includeDeleted && typeof(T).IsAssignableTo(typeof(SqlEntityBase)))
        {
            query = query.Where(e => !((SqlEntityBase)(object)e).IsDeleted);
        }

        // นำเงื่อนไขการกรองไปใช้
        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        // นับจำนวนทั้งหมด
        var totalCount = await query.CountAsync();

        // นำการเรียงลำดับไปใช้
        if (orderBy != null)
        {
            query = orderBy(query);
        }

        // ดึงรายการในหน้าที่ระบุ
        var items = await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <summary>
    /// Adds a new entity.
    /// เพิ่ม Entity ใหม่
    /// </summary>
    public virtual async Task<T> AddAsync(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        // ตั้งค่า Audit Information
        if (entity is SqlEntityBase auditableEntity)
        {
            auditableEntity.CreatedDate = DateTime.UtcNow;
            auditableEntity.IsDeleted = false;
        }

        await _dbSet.AddAsync(entity);
        return entity;
    }

    /// <summary>
    /// Adds multiple entities.
    /// เพิ่มหลาย Entity
    /// </summary>
    public virtual async Task AddRangeAsync(IEnumerable<T> entities)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));

        var entityList = entities.ToList();
        
        // ตั้งค่า Audit Information สำหรับทุก Entity
        foreach (var entity in entityList.OfType<SqlEntityBase>())
        {
            entity.CreatedDate = DateTime.UtcNow;
            entity.IsDeleted = false;
        }

        await _dbSet.AddRangeAsync(entityList);
    }

    /// <summary>
    /// Updates an existing entity.
    /// อัพเดท Entity ที่มีอยู่
    /// </summary>
    public virtual Task UpdateAsync(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        // ตั้งค่า Modified Date
        if (entity is SqlEntityBase auditableEntity)
        {
            auditableEntity.ModifiedDate = DateTime.UtcNow;
        }

        _dbSet.Update(entity);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Updates multiple entities.
    /// อัพเดทหลาย Entity
    /// </summary>
    public virtual Task UpdateRangeAsync(IEnumerable<T> entities)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));

        var entityList = entities.ToList();

        // ตั้งค่า Modified Date สำหรับทุก Entity
        foreach (var entity in entityList.OfType<SqlEntityBase>())
        {
            entity.ModifiedDate = DateTime.UtcNow;
        }

        _dbSet.UpdateRange(entityList);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Soft deletes an entity.
    /// ลบ Entity แบบ Soft Delete
    /// </summary>
    public virtual Task DeleteAsync(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        // ถ้าเป็น SqlEntityBase ให้ทำ Soft Delete
        if (entity is SqlEntityBase auditableEntity)
        {
            auditableEntity.IsDeleted = true;
            auditableEntity.ModifiedDate = DateTime.UtcNow;
            _dbSet.Update(entity);
        }
        else
        {
            // ถ้าไม่ใช่ให้ลบจริง
            _dbSet.Remove(entity);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Soft deletes an entity by ID.
    /// ลบ Entity แบบ Soft Delete ตาม ID
    /// </summary>
    public virtual async Task DeleteAsync<TId>(TId id)
    {
        if (id == null) throw new ArgumentNullException(nameof(id));

        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            await DeleteAsync(entity);
        }
    }

    /// <summary>
    /// Permanently deletes an entity.
    /// ลบ Entity ถาวร
    /// </summary>
    public virtual Task HardDeleteAsync(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Restores a soft-deleted entity.
    /// กู้คืน Entity ที่ถูก Soft Delete
    /// </summary>
    public virtual Task RestoreAsync(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        if (entity is SqlEntityBase auditableEntity)
        {
            auditableEntity.IsDeleted = false;
            auditableEntity.ModifiedDate = DateTime.UtcNow;
            _dbSet.Update(entity);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Checks if any entity matches the predicate.
    /// ตรวจสอบว่ามี Entity ที่ตรงกับเงื่อนไขหรือไม่
    /// </summary>
    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));
        return await _dbSet.AnyAsync(predicate);
    }

    /// <summary>
    /// Counts entities matching the predicate.
    /// นับจำนวน Entity ที่ตรงกับเงื่อนไข
    /// </summary>
    public virtual async Task<int> CountAsync(
        Expression<Func<T, bool>>? predicate = null, 
        bool includeDeleted = false)
    {
        IQueryable<T> query = _dbSet;

        // กรอง Entity ที่ถูก Soft Delete ออก
        if (!includeDeleted && typeof(T).IsAssignableTo(typeof(SqlEntityBase)))
        {
            query = query.Where(e => !((SqlEntityBase)(object)e).IsDeleted);
        }

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        return await query.CountAsync();
    }

    /// <summary>
    /// Gets the maximum value.
    /// หาค่าสูงสุด
    /// </summary>
    public virtual async Task<TResult?> MaxAsync<TResult>(Expression<Func<T, TResult>> selector)
    {
        if (selector == null) throw new ArgumentNullException(nameof(selector));

        if (!await _dbSet.AnyAsync())
            return default;

        return await _dbSet.MaxAsync(selector);
    }

    /// <summary>
    /// Gets the minimum value.
    /// หาค่าต่ำสุด
    /// </summary>
    public virtual async Task<TResult?> MinAsync<TResult>(Expression<Func<T, TResult>> selector)
    {
        if (selector == null) throw new ArgumentNullException(nameof(selector));

        if (!await _dbSet.AnyAsync())
            return default;

        return await _dbSet.MinAsync(selector);
    }

    /// <summary>
    /// Finds entities using specification.
    /// ค้นหา Entity โดยใช้ Specification
    /// </summary>
    public virtual async Task<IEnumerable<T>> FindAsync(ISpecification<T> specification)
    {
        if (specification == null) throw new ArgumentNullException(nameof(specification));

        var query = ApplySpecification(specification);
        return await query.ToListAsync();
    }

    /// <summary>
    /// Gets first entity using specification.
    /// ดึง Entity แรกโดยใช้ Specification
    /// </summary>
    public virtual async Task<T?> FirstOrDefaultAsync(ISpecification<T> specification)
    {
        if (specification == null) throw new ArgumentNullException(nameof(specification));

        var query = ApplySpecification(specification);
        return await query.FirstOrDefaultAsync();
    }

    /// <summary>
    /// Counts entities using specification.
    /// นับจำนวน Entity โดยใช้ Specification
    /// </summary>
    public virtual async Task<int> CountAsync(ISpecification<T> specification)
    {
        if (specification == null) throw new ArgumentNullException(nameof(specification));

        var query = ApplySpecification(specification);
        return await query.CountAsync();
    }

    /// <summary>
    /// Applies specification to the query.
    /// นำ Specification ไปใช้กับ Query
    /// </summary>
    protected virtual IQueryable<T> ApplySpecification(ISpecification<T> specification)
    {
        return SpecificationEvaluator<T>.GetQuery(_dbSet, specification);
    }
}
