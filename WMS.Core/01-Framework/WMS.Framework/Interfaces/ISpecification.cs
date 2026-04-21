using System.Linq.Expressions;

namespace WMS.Framework.Interfaces;

/// <summary>
/// Specification pattern interface for encapsulating query logic.
/// อินเทอร์เฟซ Specification Pattern สำหรับ encapsulate logic ของ Query
/// </summary>
public interface ISpecification<T>
{
    /// <summary>
    /// Filter criteria expression.
    /// นิพจน์สำหรับเงื่อนไขการกรอง
    /// </summary>
    Expression<Func<T, bool>>? Criteria { get; }
    
    /// <summary>
    /// Related entities to include.
    /// Entity ที่เกี่ยวข้องที่จะ include
    /// </summary>
    List<Expression<Func<T, object>>> Includes { get; }
    
    /// <summary>
    /// Related entities to include (string-based).
    /// Entity ที่เกี่ยวข้องที่จะ include (แบบ string)
    /// </summary>
    List<string> IncludeStrings { get; }
    
    /// <summary>
    /// Ascending order expression.
    /// นิพจน์สำหรับเรียงลำดับจากน้อยไปมาก
    /// </summary>
    Expression<Func<T, object>>? OrderBy { get; }
    
    /// <summary>
    /// Descending order expression.
    /// นิพจน์สำหรับเรียงลำดับจากมากไปน้อย
    /// </summary>
    Expression<Func<T, object>>? OrderByDescending { get; }
    
    /// <summary>
    /// Number of records to take.
    /// จำนวนรายการที่จะดึง
    /// </summary>
    int? Take { get; }
    
    /// <summary>
    /// Number of records to skip.
    /// จำนวนรายการที่จะข้าม
    /// </summary>
    int? Skip { get; }
    
    /// <summary>
    /// Include soft-deleted entities.
    /// รวม Entity ที่ถูก Soft Delete ด้วยหรือไม่
    /// </summary>
    bool IncludeDeleted { get; }
    
    /// <summary>
    /// Query without change tracking.
    /// Query โดยไม่ติดตามการเปลี่ยนแปลง
    /// </summary>
    bool AsNoTracking { get; }
    
    /// <summary>
    /// Split query for multiple includes.
    /// แยก Query สำหรับการ Include หลายตัว
    /// </summary>
    bool AsSplitQuery { get; }
}

/// <summary>
/// Base class for implementing specifications.
/// คลาสฐานสำหรับการสร้าง Specification
/// </summary>
public abstract class BaseSpecification<T> : ISpecification<T>
{
    protected BaseSpecification()
    {
        Includes = new List<Expression<Func<T, object>>>();
        IncludeStrings = new List<string>();
    }

    protected BaseSpecification(Expression<Func<T, bool>> criteria) : this()
    {
        Criteria = criteria;
    }

    public Expression<Func<T, bool>>? Criteria { get; private set; }
    public List<Expression<Func<T, object>>> Includes { get; }
    public List<string> IncludeStrings { get; }
    public Expression<Func<T, object>>? OrderBy { get; private set; }
    public Expression<Func<T, object>>? OrderByDescending { get; private set; }
    public int? Take { get; private set; }
    public int? Skip { get; private set; }
    public bool IncludeDeleted { get; private set; }
    public bool AsNoTracking { get; private set; }
    public bool AsSplitQuery { get; private set; }

    /// <summary>
    /// Adds a related entity to include in the query.
    /// เพิ่ม Entity ที่เกี่ยวข้องใน Query
    /// </summary>
    protected virtual void AddInclude(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }

    /// <summary>
    /// Adds a related entity to include in the query (string-based).
    /// เพิ่ม Entity ที่เกี่ยวข้องใน Query (แบบ string)
    /// </summary>
    protected virtual void AddInclude(string includeString)
    {
        IncludeStrings.Add(includeString);
    }

    /// <summary>
    /// Applies ascending ordering.
    /// กำหนดการเรียงลำดับจากน้อยไปมาก
    /// </summary>
    protected virtual void ApplyOrderBy(Expression<Func<T, object>> orderByExpression)
    {
        OrderBy = orderByExpression;
    }

    /// <summary>
    /// Applies descending ordering.
    /// กำหนดการเรียงลำดับจากมากไปน้อย
    /// </summary>
    protected virtual void ApplyOrderByDescending(Expression<Func<T, object>> orderByDescExpression)
    {
        OrderByDescending = orderByDescExpression;
    }

    /// <summary>
    /// Applies pagination.
    /// กำหนดการแบ่งหน้า
    /// </summary>
    protected virtual void ApplyPaging(int skip, int take)
    {
        Skip = skip;
        Take = take;
    }

    /// <summary>
    /// Includes soft-deleted entities.
    /// รวม Entity ที่ถูก Soft Delete
    /// </summary>
    protected virtual void ApplyIncludeDeleted()
    {
        IncludeDeleted = true;
    }

    /// <summary>
    /// Disables change tracking.
    /// ปิดการติดตามการเปลี่ยนแปลง
    /// </summary>
    protected virtual void ApplyAsNoTracking()
    {
        AsNoTracking = true;
    }

    /// <summary>
    /// Enables split query for multiple includes.
    /// เปิดใช้การแยก Query สำหรับการ Include หลายตัว
    /// </summary>
    protected virtual void ApplyAsSplitQuery()
    {
        AsSplitQuery = true;
    }
}
