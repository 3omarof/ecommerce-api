using Talabat.core.Entites;
using Talabat.core.Specifications;

namespace Talabat.core.Repositories.contract
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<IReadOnlyList<T>> GetByIdsAsync(IEnumerable<Guid> ids);

        Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);

        Task<T?> GetByIdWithSpecAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);

        Task<int> CountAsync(ISpecification<T> spec, CancellationToken cancellationToken = default);

        void Add(T entity);

        void Update(T entity);

        void Delete(T entity);

        IQueryable<T> GetQueryable();
    }
}