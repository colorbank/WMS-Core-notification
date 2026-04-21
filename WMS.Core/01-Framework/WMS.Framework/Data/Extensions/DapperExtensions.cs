using System.Data;
using Dapper;
using WMS.Framework.Data.Interfaces;

namespace WMS.Framework.Data.Extensions
{
    /// <summary>
    /// Extension methods สำหรับ IUnitOfWork เพื่อให้ใช้งาน Dapper ได้สะดวก
    /// </summary>
    public static class DapperExtensions
    {
        /// <summary>
        /// Query ข้อมูลผ่าน Unit of Work
        /// </summary>
        public static async Task<IEnumerable<T>> QueryAsync<T>(
            this IUnitOfWork uow, 
            string sql, 
            object? param = null, 
            int? commandTimeout = null)
        {
            return await uow.Connection.QueryAsync<T>(
                sql, 
                param, 
                uow.Transaction, 
                commandTimeout: commandTimeout);
        }

        /// <summary>
        /// Query ข้อมูลแถวเดียวผ่าน Unit of Work
        /// </summary>
        public static async Task<T?> QueryFirstOrDefaultAsync<T>(
            this IUnitOfWork uow, 
            string sql, 
            object? param = null, 
            int? commandTimeout = null)
        {
            return await uow.Connection.QueryFirstOrDefaultAsync<T>(
                sql, 
                param, 
                uow.Transaction, 
                commandTimeout: commandTimeout);
        }

        /// <summary>
        /// Query ข้อมูล Scalar value ผ่าน Unit of Work
        /// </summary>
        public static async Task<T?> ExecuteScalarAsync<T>(
            this IUnitOfWork uow, 
            string sql, 
            object? param = null, 
            int? commandTimeout = null)
        {
            return await uow.Connection.ExecuteScalarAsync<T>(
                sql, 
                param, 
                uow.Transaction, 
                commandTimeout: commandTimeout);
        }

        /// <summary>
        /// Execute command ผ่าน Unit of Work
        /// </summary>
        public static async Task<int> ExecuteAsync(
            this IUnitOfWork uow, 
            string sql, 
            object? param = null, 
            int? commandTimeout = null)
        {
            return await uow.Connection.ExecuteAsync(
                sql, 
                param, 
                uow.Transaction, 
                commandTimeout: commandTimeout);
        }

        /// <summary>
        /// Execute stored procedure ผ่าน Unit of Work
        /// </summary>
        public static async Task<IEnumerable<T>> ExecuteStoredProcedureAsync<T>(
            this IUnitOfWork uow,
            string storedProcedureName,
            object? param = null,
            int? commandTimeout = null)
        {
            return await uow.Connection.QueryAsync<T>(
                storedProcedureName,
                param,
                uow.Transaction,
                commandTimeout: commandTimeout,
                commandType: CommandType.StoredProcedure);
        }

        /// <summary>
        /// Execute stored procedure ที่ไม่ return ข้อมูล
        /// </summary>
        public static async Task<int> ExecuteStoredProcedureAsync(
            this IUnitOfWork uow,
            string storedProcedureName,
            object? param = null,
            int? commandTimeout = null)
        {
            return await uow.Connection.ExecuteAsync(
                storedProcedureName,
                param,
                uow.Transaction,
                commandTimeout: commandTimeout,
                commandType: CommandType.StoredProcedure);
        }
    }
}
