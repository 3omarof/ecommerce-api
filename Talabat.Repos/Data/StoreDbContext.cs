using Microsoft.EntityFrameworkCore;
using Talabat.core.Entites;

namespace Talabat.Repos.Data
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(StoreDbContext).Assembly,
                type => type.Namespace != null && type.Namespace.Contains("Data.Configurations")
            );
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(BaseEntity.Id))
                        .HasDefaultValueSql("NEWID()"); ;
                }
            }
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBrand> ProductBrands { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<ProductReview> ProductReviews { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<WishlistItem> WishlistItems { get; set; }
        public DbSet<Talabat.core.Entites.Order_Aggregate.Order> Orders { get; set; }
        public DbSet<Talabat.core.Entites.Order_Aggregate.OrderItem> OrderItems { get; set; }
        public DbSet<Talabat.core.Entites.Order_Aggregate.DeliveryMethod> DeliveryMethods { get; set; }
        public DbSet<Talabat.core.Entites.Order_Aggregate.OrderTransition> OrderTransitions { get; set; }
        public DbSet<Talabat.core.Entites.Order_Aggregate.PaymentInvoice> PaymentInvoices { get; set; }
    }
}