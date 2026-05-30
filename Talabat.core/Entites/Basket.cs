namespace Talabat.core.Entites
{
    public class Basket : BaseEntity
    {
        public Basket()
        { }

        public Guid? DeliveryMethodId { get; set; }

        public ICollection<BasketItem> Items { get; set; } = new List<BasketItem>();
    }
}