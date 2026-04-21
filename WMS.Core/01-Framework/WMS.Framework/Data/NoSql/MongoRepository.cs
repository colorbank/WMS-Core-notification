using MongoDB.Driver;
using System.Linq.Expressions;
using WMS.Framework.Base;
using WMS.Framework.Interfaces;

namespace WMS.Framework.Data.NoSql;

/// <summary>
/// MongoDB implementation of the generic repository.
/// การ implement Generic Repository สำหรับ MongoDB
/// </summary>
public class MongoRepository<T> : IGenericRepository<T> where T : class, IEntity
{
    protected readonly IMongoCollection<T> _collection;

    /// <summary>
    /// Initializes a new instance of MongoRepository.
    /// สร้าง MongoRepository ใหม่
    /// </summary>
    public MongoRepository(IMongoDatabase database, string collectionName)
    {
        if (database == null) throw new ArgumentNullException(nameof(database));
        if (string.IsNullOrWhiteSpace(collectionName))
            throw new ArgumentNullException(nameof(collectionName));

        _collection = database.GetCollection<T>(collectionName);
    }

    /// <summary>
    /// Gets a document by its identifier.
    /// ดึงเอกสารตาม ID
    /// </summary>
    public virtual async Task<T?> GetByIdAsync<TId>(TId id)
    {
        if (id == null) throw new ArgumentNullException(nameof(id));

        var filter = Builders<T>.Filter.Eq("_id", id.ToString());
        return await _collection.Find(filter).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Gets all documents.
    /// ดึงเอกสารทั้งหมด
    /// </summary>
    public virtual async Task<IEnumerable<T>> GetAllAsync(bool includeDeleted = false)
    {
        // สร้าง Filter: ถ้าไม่รวมที่ถูกลบ ให้กรองออก
        var filter = includeDeleted
            ? Builders<T>.Filter.Empty
            : Builders<T>.Filter.Eq(nameof(NoSqlEntityBase.IsDeleted), false);

        return await _collection.Find(filter).ToListAsync();
    }

    /// <summary>
    /// Finds documents that match the predicate.
    /// ค้นหาเอกสารที่ตรงกับเงื่อนไข
    /// </summary>
    public virtual async Task<IEnumerable<T>> FindAsync(
        Expression<Func<T, bool>> predicate, 
        bool includeDeleted = false)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));

        var filter = Builders<T>.Filter.Where(predicate);

        // เพิ่มเงื่อนไขกรองเอกสารที่ถูกลบ
        if (!includeDeleted && typeof(T).IsAssignableTo(typeof(NoSqlEntityBase)))
        {
            var deletedFilter = Builders<T>.Filter.Eq(nameof(NoSqlEntityBase.IsDeleted), false);
            filter = Builders<T>.Filter.And(filter, deletedFilter);
        }

        return await _collection.Find(filter).ToListAsync();
    }

    /// <summary>
    /// Gets a single document or null.
    /// ดึงเอกสารเดียวหรือ null
    /// </summary>
    public virtual async Task<T?> SingleOrDefaultAsync(Expression<Func<T, bool>> predicate)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));

        var results = await FindAsync(predicate);
        var resultList = results.ToList();

        // ตรวจสอบว่ามีมากกว่า 1 รายการหรือไม่
        if (resultList.Count > 1)
            throw new InvalidOperationException("Sequence contains more than one element");

        return resultList.FirstOrDefault();
    }

    /// <summary>
    /// Gets the first document or null.
    /// ดึงเอกสารแรกหรือ null
    /// </summary>
    public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));

        var filter = Builders<T>.Filter.Where(predicate);
        return await _collection.Find(filter).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Gets a page of documents.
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

        // สร้าง Base Filter
        var filter = includeDeleted
            ? Builders<T>.Filter.Empty
            : Builders<T>.Filter.Eq(nameof(NoSqlEntityBase.IsDeleted), false);

        // เพิ่มเงื่อนไขการกรอง
        if (predicate != null)
        {
            var predicateFilter = Builders<T>.Filter.Where(predicate);
            filter = Builders<T>.Filter.And(filter, predicateFilter);
        }

        // นับจำนวนทั้งหมด
        var totalCount = await _collection.CountDocumentsAsync(filter);

        // ดึงรายการในหน้าที่ระบุ
        var findFluent = _collection.Find(filter)
            .Skip((pageIndex - 1) * pageSize)
            .Limit(pageSize);

        var items = await findFluent.ToListAsync();

        return (items, (int)totalCount);
    }

    /// <summary>
    /// Adds a new document.
    /// เพิ่มเอกสารใหม่
    /// </summary>
    public virtual async Task<T> AddAsync(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        // ตั้งค่า Audit Information
        if (entity is NoSqlEntityBase mongoEntity)
        {
            mongoEntity.CreatedDate = DateTime.UtcNow;
            mongoEntity.IsDeleted = false;
        }

        await _collection.InsertOneAsync(entity);
        return entity;
    }

    /// <summary>
    /// Adds multiple documents.
    /// เพิ่มหลายเอกสาร
    /// </summary>
    public virtual async Task AddRangeAsync(IEnumerable<T> entities)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));

        var entityList = entities.ToList();

        // ตั้งค่า Audit Information สำหรับทุกเอกสาร
        foreach (var entity in entityList.OfType<NoSqlEntityBase>())
        {
            entity.CreatedDate = DateTime.UtcNow;
            entity.IsDeleted = false;
        }

        await _collection.InsertManyAsync(entityList);
    }

    /// <summary>
    /// Updates an existing document.
    /// อัพเดทเอกสารที่มีอยู่
    /// </summary>
    public virtual async Task UpdateAsync(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        if (entity is NoSqlEntityBase mongoEntity)
        {
            // ตั้งค่า Modified Date
            mongoEntity.ModifiedDate = DateTime.UtcNow;

            // Replace เอกสารเดิมด้วยเอกสารใหม่
            var filter = Builders<T>.Filter.Eq("_id", mongoEntity.Id);
            await _collection.ReplaceOneAsync(filter, entity);
        }
    }

    /// <summary>
    /// Updates multiple documents.
    /// อัพเดทหลายเอกสาร
    /// </summary>
    public virtual async Task UpdateRangeAsync(IEnumerable<T> entities)
    {
        if (entities == null) throw new ArgumentNullException(nameof(entities));

        // อัพเดททีละเอกสาร
        foreach (var entity in entities)
        {
            await UpdateAsync(entity);
        }
    }

    /// <summary>
    /// Soft deletes a document.
    /// ลบเอกสารแบบ Soft Delete
    /// </summary>
    public virtual async Task DeleteAsync(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        if (entity is NoSqlEntityBase mongoEntity)
        {
            // ตั้งค่า IsDeleted เป็น true
            mongoEntity.IsDeleted = true;
            mongoEntity.ModifiedDate = DateTime.UtcNow;

            var filter = Builders<T>.Filter.Eq("_id", mongoEntity.Id);
            await _collection.ReplaceOneAsync(filter, entity);
        }
    }

    /// <summary>
    /// Soft deletes a document by ID.
    /// ลบเอกสารแบบ Soft Delete ตาม ID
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
    /// Permanently deletes a document.
    /// ลบเอกสารถาวร
    /// </summary>
    public virtual async Task HardDeleteAsync(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        if (entity is NoSqlEntityBase mongoEntity)
        {
            var filter = Builders<T>.Filter.Eq("_id", mongoEntity.Id);
            await _collection.DeleteOneAsync(filter);
        }
    }

    /// <summary>
    /// Restores a soft-deleted document.
    /// กู้คืนเอกสารที่ถูก Soft Delete
    /// </summary>
    public virtual async Task RestoreAsync(T entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        if (entity is NoSqlEntityBase mongoEntity)
        {
            // ตั้งค่า IsDeleted เป็น false
            mongoEntity.IsDeleted = false;
            mongoEntity.ModifiedDate = DateTime.UtcNow;

            var filter = Builders<T>.Filter.Eq("_id", mongoEntity.Id);
            await _collection.ReplaceOneAsync(filter, entity);
        }
    }

    /// <summary>
    /// Checks if any document matches the predicate.
    /// ตรวจสอบว่ามีเอกสารที่ตรงกับเงื่อนไขหรือไม่
    /// </summary>
    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
    {
        if (predicate == null) throw new ArgumentNullException(nameof(predicate));

        var filter = Builders<T>.Filter.Where(predicate);
        var count = await _collection.CountDocumentsAsync(filter, new CountOptions { Limit = 1 });
        return count > 0;
    }

    /// <summary>
    /// Counts documents matching the predicate.
    /// นับจำนวนเอกสารที่ตรงกับเงื่อนไข
    /// </summary>
    public virtual async Task<int> CountAsync(
        Expression<Func<T, bool>>? predicate = null, 
        bool includeDeleted = false)
    {
        // สร้าง Base Filter
        var filter = includeDeleted
            ? Builders<T>.Filter.Empty
            : Builders<T>.Filter.Eq(nameof(NoSqlEntityBase.IsDeleted), false);

        // เพิ่มเงื่อนไขการกรอง
        if (predicate != null)
        {
            var predicateFilter = Builders<T>.Filter.Where(predicate);
            filter = Builders<T>.Filter.And(filter, predicateFilter);
        }

        return (int)await _collection.CountDocumentsAsync(filter);
    }

    /// <summary>
    /// Gets the maximum value.
    /// หาค่าสูงสุด
    /// </summary>
    public virtual async Task<TResult?> MaxAsync<TResult>(Expression<Func<T, TResult>> selector)
    {
        if (selector == null) throw new ArgumentNullException(nameof(selector));

        var items = await _collection.Find(Builders<T>.Filter.Empty).ToListAsync();
        if (!items.Any())
            return default;

        return items.Max(selector.Compile());
    }

    /// <summary>
    /// Gets the minimum value.
    /// หาค่าต่ำสุด
    /// </summary>
    public virtual async Task<TResult?> MinAsync<TResult>(Expression<Func<T, TResult>> selector)
    {
        if (selector == null) throw new ArgumentNullException(nameof(selector));

        var items = await _collection.Find(Builders<T>.Filter.Empty).ToListAsync();
        if (!items.Any())
            return default;

        return items.Min(selector.Compile());
    }

    /// <summary>
    /// Finds documents using specification.
    /// ค้นหาเอกสารโดยใช้ Specification
    /// </summary>
    public virtual async Task<IEnumerable<T>> FindAsync(ISpecification<T> specification)
    {
        if (specification == null) throw new ArgumentNullException(nameof(specification));

        var filter = specification.Criteria != null
            ? Builders<T>.Filter.Where(specification.Criteria)
            : Builders<T>.Filter.Empty;

        return await _collection.Find(filter).ToListAsync();
    }

    /// <summary>
    /// Gets first document using specification.
    /// ดึงเอกสารแรกโดยใช้ Specification
    /// </summary>
    public virtual async Task<T?> FirstOrDefaultAsync(ISpecification<T> specification)
    {
        if (specification == null) throw new ArgumentNullException(nameof(specification));

        var items = await FindAsync(specification);
        return items.FirstOrDefault();
    }

    /// <summary>
    /// Counts documents using specification.
    /// นับจำนวนเอกสารโดยใช้ Specification
    /// </summary>
    public virtual async Task<int> CountAsync(ISpecification<T> specification)
    {
        if (specification == null) throw new ArgumentNullException(nameof(specification));

        var filter = specification.Criteria != null
            ? Builders<T>.Filter.Where(specification.Criteria)
            : Builders<T>.Filter.Empty;

        return (int)await _collection.CountDocumentsAsync(filter);
    }
}
