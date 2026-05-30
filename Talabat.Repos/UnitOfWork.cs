using Microsoft.EntityFrameworkCore.Storage;
using Talabat.core.Repositories.contract;
using Talabat.Repos.Data;

namespace Talabat.Repos
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbContext;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> SaveChangesAsync()
            => await _dbContext.SaveChangesAsync();

        public async Task BeginTransactionAsync()
            => _transaction = await _dbContext.Database.BeginTransactionAsync();

        public async Task CommitAsync()
        {
            if (_transaction is not null)
                await _transaction.CommitAsync();
        }

        public async Task RollbackAsync()
        {
            if (_transaction is not null)
                await _transaction.RollbackAsync();
        }

        public async ValueTask DisposeAsync()
        {
            if (_transaction is not null)
                await _transaction.DisposeAsync();
            await _dbContext.DisposeAsync();
        }
    }
}
