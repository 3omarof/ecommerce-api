using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.core.Specifications.ProductSpecs
{
    public class ProductParamsSpec
    {
        public Guid? BrandId { get; set; }
        public Guid? CategoryId { get; set; }
        public string? Sort { get; set; }
        public int PageSize { get; set; } = 5;
        public int PageIndex { get; set; } = 1;
        public string? Search { get; set; }

    }
}

