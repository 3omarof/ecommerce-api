using Talabat.core.Shared.Results;

namespace Talabat.core.Shared.Errors
{
    public static class InventoryErrors
    {
        public static readonly Error InvalidQuantity =
            new("Inventory.InvalidQuantity", "Quantity must be greater than zero.");

        public static Error InsufficientStock(string productName, int available)
            => new("Inventory.InsufficientStock",
                   $"Only {available} unit(s) of '{productName}' available.");

        public static readonly Error ProductNotFound =
            new("Inventory.ProductNotFound", "Product not found.");
    }
}
