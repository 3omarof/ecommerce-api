using Talabat.core.Specifications.ProductSpecs;

namespace TalabatAPI.Helpers
{
    public class Pagination<T>
    {
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int Count { get; set; }
        public IReadOnlyList<T> Data { get; set; }

        public Pagination(PaginationParams<T> paginationParams)
        {
            PageIndex = paginationParams.PageIndex;
            PageSize = paginationParams.PageSize;
            Count = paginationParams.Count;
            Data = paginationParams.Data;
        }
    }
}
