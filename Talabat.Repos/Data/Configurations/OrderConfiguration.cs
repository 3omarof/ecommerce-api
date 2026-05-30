using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talabat.core.Entites.Order_Aggregate;

namespace Talabat.Repos.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.UserId)
                .IsRequired();

            builder.Property(o => o.UserEmail)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(o => o.OrderDate)
                .IsRequired();

            builder.Property(o => o.Subtotal)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(o => o.Status)
                .HasConversion(
                    o => o.ToString(),
                    o => (OrderStatus)Enum.Parse(typeof(OrderStatus), o)
                )
                .IsRequired();

            builder.Property(o => o.PaymentType)
                .HasConversion(
                    o => o.ToString(),
                    o => (PaymentType)Enum.Parse(typeof(PaymentType), o)
                )
                .IsRequired();

            builder.Property(o => o.PaymentStatus)
                .HasConversion(
                    o => o.ToString(),
                    o => (PaymentStatus)Enum.Parse(typeof(PaymentStatus), o)
                )
                .IsRequired();

            builder.Property(o => o.PaymentReference)
                .HasMaxLength(256);

            builder.OwnsOne(o => o.ShippingAddress, a =>
            {
                a.WithOwner();
            });

            builder.HasMany(o => o.Items)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.Transitions)
                .WithOne(ot => ot.Order)
                .HasForeignKey(ot => ot.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.PaymentInvoices)
                .WithOne(pi => pi.Order)  
                .HasForeignKey(pi => pi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable("Orders");
        }
    }
}