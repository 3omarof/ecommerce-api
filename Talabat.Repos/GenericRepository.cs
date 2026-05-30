using Microsoft.EntityFrameworkCore;
using Talabat.core.Entites;
using Talabat.core.Repositories.contract;
using Talabat.core.Specifications;
using Talabat.Repos.Data;

namespace Talabat.Repos
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly StoreDbContext _dbContext;

        public GenericRepository(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<T>> GetByIdsAsync(IEnumerable<Guid> ids)
        {
            return await _dbContext.Set<T>()
                .Where(entity => ids.Contains(entity.Id))
                .ToListAsync();
        }

        public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<T>().ToListAsync(cancellationToken);
        }

        public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<T>().FindAsync([id], cancellationToken: cancellationToken);
        }

        public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> spec, CancellationToken cancellationToken = default)
        {
            return await ApplySpecifications(spec).ToListAsync(cancellationToken);
        }

        public async Task<T?> GetByIdWithSpecAsync(ISpecification<T> spec, CancellationToken cancellationToken = default)
        {
            return await ApplySpecifications(spec).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<int> CountAsync(ISpecification<T> spec, CancellationToken cancellationToken = default)
        {
            return await ApplySpecifications(spec, ignorePagination: true).CountAsync(cancellationToken);
        }

        public void Add(T entity)
        {
            _dbContext.Set<T>().Add(entity);
        }

        public void Update(T entity)
        {
            _dbContext.Set<T>().Update(entity);
        }

        public void Delete(T entity)
        {
            _dbContext.Set<T>().Remove(entity);
        }

        public IQueryable<T> GetQueryable() => _dbContext.Set<T>();

        private IQueryable<T> ApplySpecifications(ISpecification<T> spec, bool ignorePagination = false)
        {
            return SpecificationEvaluator<T>.GetQuery(_dbContext.Set<T>(), spec, ignorePagination);
        }
    }
}