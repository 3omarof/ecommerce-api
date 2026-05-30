using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entites;

namespace Talabat.core.Specifications.ProductSpecs
{
    public class ProductWithCriteriaAndCountSpecification:BaseSpecification<Product>
    {
        public ProductWithCriteriaAndCountSpecification(ProductParamsSpec productParams)
        : base
         (p =>
                 (string.IsNullOrEmpty(productParams.Search) || p.Name.ToLower().Contains(productParams.Search.ToLower()))
            &&
                 (!productParams.CategoryId.HasValue || p.CategoryId == productParams.CategoryId)
            &&
                 (!productParams.BrandId.HasValue || p.BrandId == productParams.BrandId)
         )
        {  }
    }
}


