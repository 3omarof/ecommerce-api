namespace TalabatAPI.DTOs
{
    public class ProductDto
    {
        public Guid ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public decimal AverageRating { get; set; }
        public int AvailableQuantity { get; set; }
    }
}

