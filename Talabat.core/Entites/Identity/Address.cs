namespace Talabat.core.Entites.Identity
{
    public class Address
    {
        public Guid ID { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }

        public string AppUserId { get; set; }
    }
}
