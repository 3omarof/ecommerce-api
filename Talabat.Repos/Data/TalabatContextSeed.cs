using Talabat.core.Entites;

namespace Talabat.Repos.Data
{
    public static class TalabatContextSeed
    {
        public static async Task SeedAsync(StoreDbContext _dbContext)
        {
            if (!_dbContext.ProductBrands.Any())
            {
                var brands = new List<ProductBrand>
                {
                    new ProductBrand { Name = "Nike" },
                    new ProductBrand { Name = "Adidas" },
                    new ProductBrand { Name = "Puma" }
                };

                foreach (var brand in brands)
                {
                    _dbContext.ProductBrands.Add(brand);
                }
                await _dbContext.SaveChangesAsync();
            }

            if (!_dbContext.ProductCategories.Any())
            {
                var categories = new List<ProductCategory>
                {
                    new ProductCategory { Name = "Shoes" },
                    new ProductCategory { Name = "T-Shirts" },
                    new ProductCategory { Name = "Pants" }
                };

                foreach (var category in categories)
                {
                    _dbContext.ProductCategories.Add(category);
                }
                await _dbContext.SaveChangesAsync();
            }

            if (!_dbContext.DeliveryMethods.Any())
            {
                var deliveryMethods = new List<core.Entites.Order_Aggregate.DeliveryMethod>
                {
                    new core.Entites.Order_Aggregate.DeliveryMethod { ShortName = "Standard", Description = "3-5 days", DeliveryTime = "3-5 Days", Cost = 5.0m },
                    new core.Entites.Order_Aggregate.DeliveryMethod { ShortName = "Fast", Description = "1-2 days", DeliveryTime = "1-2 Days", Cost = 10.0m }
                };

                foreach (var method in deliveryMethods)
                {
                    _dbContext.DeliveryMethods.Add(method);
                }
                await _dbContext.SaveChangesAsync();
            }

            if (!_dbContext.Products.Any())
            {
                var brand = _dbContext.ProductBrands.First();
                var category = _dbContext.ProductCategories.First();

                var products = new List<Product>
                {
                    new Product
                    {
                        Name = "Nike Air Zoom Pegasus",
                        Description = "Lightweight running shoes with responsive cushioning.",
                        PictureUrl = "images/products/nike-pegasus.png",
                        Price = 125.00m,
                        OnHandQuantity = 50,
                        ReservedQuantity = 0,
                        LowStockThreshold = 10,
                        BrandId = brand.Id,
                        CategoryId = category.Id
                    },
                    new Product
                    {
                        Name = "Adidas Ultraboost",
                        Description = "High-performance running shoes with energy-returning boost technology.",
                        PictureUrl = "images/products/adidas-ultraboost.png",
                        Price = 180.00m,
                        OnHandQuantity = 30,
                        ReservedQuantity = 0,
                        LowStockThreshold = 5,
                       BrandId = brand.Id,
                        CategoryId = category.Id
                    },
                    new Product
                    {
                        Name = "Puma RS-X",
                        Description = "Retro-inspired sneakers with a bold look and comfortable cushioning.",
                        PictureUrl = "images/products/puma-rs-x.png",
                        Price = 110.00m,
                        OnHandQuantity = 20,
                        ReservedQuantity = 0,
                        LowStockThreshold = 5,
                        BrandId = brand.Id,
                        CategoryId = category.Id
                    }
                };

                foreach (var product in products)
                {
                    _dbContext.Products.Add(product);
                }
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}