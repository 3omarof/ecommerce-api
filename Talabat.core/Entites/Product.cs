using Talabat.core.Shared.Errors;
using Talabat.core.Shared.Results;

namespace Talabat.core.Entites
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PictureUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal AverageRating { get; set; } = 0;
        public int ReviewCount { get; set; } = 0;

        public int OnHandQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int AvailableQuantity => OnHandQuantity - ReservedQuantity;
        public int LowStockThreshold { get; set; } = 10;
        public bool IsLowStock => AvailableQuantity <= LowStockThreshold;

        public Guid BrandId { get; set; }
        public ProductBrand ProductBrand { get; set; } = null!;
        public Guid CategoryId { get; set; }
        public ProductCategory ProductCategory { get; set; } = null!;
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public Result Reserve(int quantity)
        {
            if (quantity <= 0)
                return Result.Failure(InventoryErrors.InvalidQuantity);
            if (quantity > AvailableQuantity)
                return Result.Failure(InventoryErrors.InsufficientStock(Name, AvailableQuantity));
            ReservedQuantity += quantity;
            return Result.Success();
        }

        public Result ConfirmReservation(int quantity)
        {
            if (quantity > ReservedQuantity)
                return Result.Failure(InventoryErrors.InvalidQuantity);
            OnHandQuantity -= quantity;
            ReservedQuantity -= quantity;
            return Result.Success();
        }

        public void ReleaseReservation(int quantity)
        {
            ReservedQuantity = Math.Max(0, ReservedQuantity - quantity);
        }
    }
}