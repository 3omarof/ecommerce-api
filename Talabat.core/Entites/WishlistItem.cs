using System.ComponentModel.DataAnnotations.Schema;

namespace Talabat.core.Entites
{
    public class WishlistItem : BaseEntity
    {
        public Guid ProductId { get; set; }

        [ForeignKey("Wishlist")]
        public Guid WishlistId { get; set; }

        public Wishlist Wishlist { get; set; } = null!;
    }
}