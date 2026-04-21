using System.Data;

namespace WMS.Framework.Data.Interfaces
{
    /// <summary>
    /// Factory interface สำหรับสร้าง Database Connection และ Unit of Work
    /// </summary>
    public interface IDbConnectionFactory
    {
        /// <summary>
        /// สร้าง Database Connection
        /// </summary>
        /// <returns>IDbConnection instance</returns>
        IDbConnection CreateConnection();

        /// <summary>
        /// สร้าง Unit of Work พร้อม Transaction
        /// </summary>
        /// <returns>IUnitOfWork instance</returns>
        IUnitOfWork BeginTransaction();

        /// <summary>
        /// ดำเนินการ Query ที่ return ข้อมูล
        /// </summary>
        Task<IEnumerable<T>> QueryAsync<T>(string sql, object? param = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// ดำเนินการ Query ที่ return ข้อมูลแถวเดียว
        /// </summary>
        Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? param = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// ดำเนินการ Query ที่ return ข้อมูลค่าเดียว (Scalar)
        /// </summary>
        Task<T?> ExecuteScalarAsync<T>(string sql, object? param = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// ดำเนินการ Command (INSERT, UPDATE, DELETE)
        /// </summary>
        Task<int> ExecuteAsync(string sql, object? param = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// ตรวจสอบการเชื่อมต่อฐานข้อมูล
        /// </summary>
        Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default);
    }
}
