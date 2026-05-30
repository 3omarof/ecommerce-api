namespace TalabatAPI.DTOs
{
    public class BasketItemRequest
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class UpdateBasket
    {
        public Guid? Id { get; set; }
        public List<BasketItemRequest> Items { get; set; }
    }

    public class BasketItemDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }

    public class BasketDtoResponse
    {
        public Guid Id { get; set; }
        public List<BasketItemDto> Items { get; set; } = new();
        public decimal TotalAmount => Items.Sum(i => i.LineTotal);
    }
}