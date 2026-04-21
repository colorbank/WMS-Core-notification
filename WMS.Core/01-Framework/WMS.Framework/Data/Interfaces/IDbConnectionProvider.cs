using System.Data;

namespace WMS.Framework.Data.Interfaces
{
    /// <summary>
    /// Interface สำหรับสร้าง Database Connection
    /// </summary>
    public interface IDbConnectionProvider
    {
        /// <summary>
        /// สร้าง IDbConnection instance
        /// </summary>
        /// <returns>Database connection object</returns>
        IDbConnection CreateConnection();

        /// <summary>
        /// ตรวจสอบการเชื่อมต่อฐานข้อมูล
        /// </summary>
        /// <returns>true ถ้าเชื่อมต่อได้, false ถ้าไม่สามารถเชื่อมต่อได้</returns>
        Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default);
    }
}
