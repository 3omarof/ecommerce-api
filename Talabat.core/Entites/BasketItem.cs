namespace Talabat.core.Entites
{
    public class BasketItem : BaseEntity
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string PictureUrl { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public string BasketId { get; set; } = string.Empty;
        public Basket Basket { get; set; } = null!;
    }
}