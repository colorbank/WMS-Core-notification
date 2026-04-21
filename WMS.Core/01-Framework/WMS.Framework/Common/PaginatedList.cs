using Microsoft.EntityFrameworkCore;

namespace WMS.Framework.Common;

/// <summary>
/// Represents a paginated list of items with metadata about pagination.
/// แทนรายการข้อมูลที่แบ่งหน้าพร้อม metadata เกี่ยวกับการแบ่งหน้า
/// </summary>
/// <typeparam name="T">The type of items in the list. / ชนิดของรายการในลิสต์</typeparam>
public class PaginatedList<T>
{
    /// <summary>
    /// Gets the items in the current page.
    /// รับรายการในหน้าปัจจุบัน
    /// </summary>
    public List<T> Items { get; private set; }
    
    /// <summary>
    /// Gets the current page index (1-based).
    /// รับหมายเลขหน้าปัจจุบัน (เริ่มที่ 1)
    /// </summary>
    public int PageIndex { get; private set; }
    
    /// <summary>
    /// Gets the total number of pages.
    /// รับจำนวนหน้าทั้งหมด
    /// </summary>
    public int TotalPages { get; private set; }
    
    /// <summary>
    /// Gets the total number of items across all pages.
    /// รับจำนวนรายการทั้งหมดในทุกหน้า
    /// </summary>
    public int TotalCount { get; private set; }
    
    /// <summary>
    /// Gets the number of items per page.
    /// รับจำนวนรายการต่อหน้า
    /// </summary>
    public int PageSize { get; private set; }
    
    /// <summary>
    /// Gets a value indicating whether there is a previous page.
    /// รับค่าที่บอกว่ามีหน้าก่อนหน้าหรือไม่
    /// </summary>
    public bool HasPreviousPage => PageIndex > 1;
    
    /// <summary>
    /// Gets a value indicating whether there is a next page.
    /// รับค่าที่บอกว่ามีหน้าถัดไปหรือไม่
    /// </summary>
    public bool HasNextPage => PageIndex < TotalPages;
    
    /// <summary>
    /// Gets the index of the first item on the current page.
    /// รับหมายเลขรายการแรกในหน้าปัจจุบัน
    /// </summary>
    public int FirstItemIndex => (PageIndex - 1) * PageSize + 1;
    
    /// <summary>
    /// Gets the index of the last item on the current page.
    /// รับหมายเลขรายการสุดท้ายในหน้าปัจจุบัน
    /// </summary>
    public int LastItemIndex => Math.Min(FirstItemIndex + PageSize - 1, TotalCount);

    /// <summary>
    /// Initializes a new instance of PaginatedList.
    /// สร้าง PaginatedList ใหม่
    /// </summary>
    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        Items = items;
        TotalCount = count;
        PageSize = pageSize;
        PageIndex = pageIndex;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
    }

    /// <summary>
    /// Creates a paginated list from a queryable source asynchronously.
    /// สร้างรายการแบบแบ่งหน้าจาก Queryable แบบ Async
    /// </summary>
    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
    {
        // ตรวจสอบและปรับค่า pageIndex ให้ถูกต้อง
        if (pageIndex < 1)
            pageIndex = 1;

        // ตรวจสอบและปรับค่า pageSize ให้ถูกต้อง
        if (pageSize < 1)
            pageSize = 10;

        // นับจำนวนรายการทั้งหมด
        var count = await source.CountAsync();
        
        // ดึงรายการในหน้าที่ระบุ
        var items = await source
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }

    /// <summary>
    /// Creates a paginated list from an enumerable source.
    /// สร้างรายการแบบแบ่งหน้าจาก Enumerable
    /// </summary>
    public static PaginatedList<T> Create(IEnumerable<T> source, int pageIndex, int pageSize)
    {
        // ตรวจสอบและปรับค่า pageIndex ให้ถูกต้อง
        if (pageIndex < 1)
            pageIndex = 1;

        // ตรวจสอบและปรับค่า pageSize ให้ถูกต้อง
        if (pageSize < 1)
            pageSize = 10;

        // แปลงเป็น Array เพื่อประสิทธิภาพ
        var enumerable = source as T[] ?? source.ToArray();
        var count = enumerable.Length;
        
        // ดึงรายการในหน้าที่ระบุ
        var items = enumerable
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }

    /// <summary>
    /// Creates an empty paginated list.
    /// สร้างรายการแบบแบ่งหน้าที่ว่างเปล่า
    /// </summary>
    public static PaginatedList<T> Empty()
    {
        return new PaginatedList<T>(new List<T>(), 0, 1, 10);
    }
}
