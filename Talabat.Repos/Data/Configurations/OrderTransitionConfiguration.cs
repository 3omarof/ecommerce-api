using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talabat.core.Entites.Order_Aggregate;

namespace Talabat.Repos.Data.Configurations
{
    public class OrderTransitionConfiguration : IEntityTypeConfiguration<OrderTransition>
    {
        public void Configure(EntityTypeBuilder<OrderTransition> builder)
        {
            builder.HasKey(ot => ot.Id);

            builder.Property(ot => ot.OrderId)
                .IsRequired();

            builder.Property(ot => ot.FromStatus)
                .HasConversion(
                    s => s.ToString(),
                    s => (OrderStatus)Enum.Parse(typeof(OrderStatus), s)
                )
                .IsRequired();

            builder.Property(ot => ot.ToStatus)
                .HasConversion(
                    s => s.ToString(),
                    s => (OrderStatus)Enum.Parse(typeof(OrderStatus), s)
                )
                .IsRequired();

            builder.Property(ot => ot.PerformedBy)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(ot => ot.Note)
                .HasMaxLength(1000);

            builder.Property(ot => ot.OccurredAt)
                .IsRequired();

            builder.HasOne(ot => ot.Order)
                .WithMany(o => o.Transitions)
                .HasForeignKey(ot => ot.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable("OrderTransitions");
        }
    }
}
