using Talabat.core.Shared.Results;

namespace Talabat.core.Shared.Errors
{
    public static class BasketErrors
    {
        public static readonly Error BasketNotFound = new("Basket.NotFound", "Basket not found.");
        public static readonly Error BasketEmpty    = new("Basket.Empty", "Basket has no items.");
    }
}
