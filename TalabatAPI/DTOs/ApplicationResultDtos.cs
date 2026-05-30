using System;
using System.Collections.Generic;

namespace TalabatAPI.DTOs
{
    public class ReviewResultDto
    {
        public Guid ID { get; set; }
        public Guid ProductId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Content { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
    }

    public class WishlistResultDto
    {
        public string BuyerEmail { get; set; } = string.Empty;
        public List<WishlistItemResultDto> Items { get; set; } = new();
    }

    public class WishlistItemResultDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string PictureUrl { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public bool IsAvailable { get; set; }
    }

   
}

