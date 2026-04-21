using System.Data;
using WMS.Framework.Data.Interfaces;

namespace WMS.Framework.Data.UnitOfWork
{
    /// <summary>
    /// Unit of Work implementation สำหรับจัดการ Transaction
    /// </summary>
    public class DapperUnitOfWork : IUnitOfWork
    {
        private bool _disposed;

        public IDbConnection Connection { get; }
        public IDbTransaction? Transaction { get; private set; }

        public DapperUnitOfWork(IDbConnection connection)
        {
            Connection = connection ?? throw new ArgumentNullException(nameof(connection));
            
            if (Connection.State != ConnectionState.Open)
            {
                Connection.Open();
            }

            Transaction = Connection.BeginTransaction();
        }

        public Task CommitAsync()
        {
            if (Transaction == null)
                throw new InvalidOperationException("Transaction has already been committed or rolled back.");

            try
            {
                Transaction.Commit();
                return Task.CompletedTask;
            }
            finally
            {
                Transaction.Dispose();
                Transaction = null;
            }
        }

        public Task RollbackAsync()
        {
            if (Transaction == null)
                throw new InvalidOperationException("Transaction has already been committed or rolled back.");

            try
            {
                Transaction.Rollback();
                return Task.CompletedTask;
            }
            finally
            {
                Transaction.Dispose();
                Transaction = null;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                Transaction?.Dispose();
                Connection?.Dispose();
            }

            _disposed = true;
        }
    }
}
