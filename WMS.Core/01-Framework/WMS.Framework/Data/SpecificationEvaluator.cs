using Microsoft.EntityFrameworkCore;
using WMS.Framework.Interfaces;

namespace WMS.Framework.Data;

/// <summary>
/// Evaluates and applies a specification to an IQueryable.
/// ประเมินและนำ Specification ไปใช้กับ IQueryable
/// </summary>
public static class SpecificationEvaluator<T> where T : class
{
    /// <summary>
    /// Applies the specification to the query.
    /// นำ Specification ไปใช้กับ Query
    /// </summary>
    /// <param name="inputQuery">The input query / Query ต้นทาง</param>
    /// <param name="specification">The specification to apply / Specification ที่จะนำไปใช้</param>
    /// <returns>Modified query / Query ที่ถูกปรับแต่งแล้ว</returns>
    public static IQueryable<T> GetQuery(
        IQueryable<T> inputQuery,
        ISpecification<T> specification)
    {
        var query = inputQuery;

        // นำเงื่อนไขการกรองไปใช้
        if (specification.Criteria != null)
        {
            query = query.Where(specification.Criteria);
        }

        // รวม Entity ที่เกี่ยวข้อง (Expression-based)
        query = specification.Includes
            .Aggregate(query, (current, include) => current.Include(include));

        // รวม Entity ที่เกี่ยวข้อง (String-based)
        query = specification.IncludeStrings
            .Aggregate(query, (current, include) => current.Include(include));

        // นำการเรียงลำดับไปใช้
        if (specification.OrderBy != null)
        {
            query = query.OrderBy(specification.OrderBy);
        }
        else if (specification.OrderByDescending != null)
        {
            query = query.OrderByDescending(specification.OrderByDescending);
        }

        // นำการข้ามรายการไปใช้ (สำหรับ Pagination)
        if (specification.Skip.HasValue)
        {
            query = query.Skip(specification.Skip.Value);
        }

        // นำการจำกัดจำนวนรายการไปใช้ (สำหรับ Pagination)
        if (specification.Take.HasValue)
        {
            query = query.Take(specification.Take.Value);
        }

        // ปิดการติดตามการเปลี่ยนแปลง (ถ้าระบุ)
        if (specification.AsNoTracking)
        {
            query = query.AsNoTracking();
        }

        return query;
    }
}
