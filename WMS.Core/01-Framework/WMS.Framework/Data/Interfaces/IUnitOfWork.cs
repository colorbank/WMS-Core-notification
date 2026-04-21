using System.Data;

namespace WMS.Framework.Data.Interfaces
{
    /// <summary>
    /// Interface สำหรับจัดการ Unit of Work pattern พร้อม Transaction support
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Database connection ที่ใช้งานอยู่
        /// </summary>
        IDbConnection Connection { get; }

        /// <summary>
        /// Transaction ที่ใช้งานอยู่
        /// </summary>
        IDbTransaction? Transaction { get; }

        /// <summary>
        /// Commit transaction
        /// </summary>
        Task CommitAsync();

        /// <summary>
        /// Rollback transaction
        /// </summary>
        Task RollbackAsync();
    }
}
