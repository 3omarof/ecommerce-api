using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.core.Shared.Results
{
    public static class BasketErrors
    {
        public static readonly Error BasketNotFound = new("Basket.NotFound", "The basket was not found");
        public static readonly Error BasketEmpty = new("Basket.Empty", "The basket is empty");
    }
}
