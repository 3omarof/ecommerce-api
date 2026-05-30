using System.Collections.Generic;

namespace TalabatAPI.DTOs
{
    public class WishlistDto
    {
        public string BuyerEmail { get; set; } = string.Empty;
        public List<WishlistItemDto> Items { get; set; } = new List<WishlistItemDto>();
    }

    public class WishlistItemDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string PictureUrl { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public bool IsAvailable { get; set; }
    }
}

