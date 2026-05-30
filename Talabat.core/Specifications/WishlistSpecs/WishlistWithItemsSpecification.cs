using Talabat.core.Entites;

namespace Talabat.core.Specifications.WishlistSpecs
{
    public class WishlistWithItemsSpecification : BaseSpecification<Wishlist>
    {
        public WishlistWithItemsSpecification(string buyerEmail) 
            : base(w => w.BuyerEmail == buyerEmail)
        {
            Includes.Add(w => w.Items);
        }
    }
}
