using System.Collections.Generic;

namespace Talabat.core.Entites
{
    public class Wishlist : BaseEntity
    {
        public string BuyerEmail { get; set; } = string.Empty;
        public ICollection<WishlistItem> Items { get; set; } = new List<WishlistItem>();
    }
}