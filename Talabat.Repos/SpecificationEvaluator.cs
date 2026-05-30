using Microsoft.EntityFrameworkCore;
using Talabat.core.Entites;
using Talabat.core.Specifications;

namespace Talabat.Repos
{
    internal class SpecificationEvaluator<T> where T : BaseEntity
    {
        public static IQueryable<T> GetQuery(IQueryable<T> dbset, ISpecification<T> spec, bool ignorePagination = false)
        {
            var query = dbset;

            if (spec.Criteria is not null)
                query = query.Where(spec.Criteria);

            if (spec.OrderBy is not null)
                query = query.OrderBy(spec.OrderBy);
            else if (spec.OrderByDesc is not null)
                query = query.OrderByDescending(spec.OrderByDesc);

            query = spec.Includes.Aggregate(query, (currentQuery, includeExpression) => currentQuery.Include(includeExpression));

            if (!ignorePagination && spec.IsPaginateEnabled)
                query = query.Skip(spec.Skip).Take(spec.Take);

            return query;
        }
    }
}
