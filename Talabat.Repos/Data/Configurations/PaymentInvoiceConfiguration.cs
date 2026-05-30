using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talabat.core.Entites.Order_Aggregate;

namespace Talabat.Repos.Data.Configurations
{
    public class PaymentInvoiceConfiguration : IEntityTypeConfiguration<PaymentInvoice>
    {
        public void Configure(EntityTypeBuilder<PaymentInvoice> builder)
        {
            builder.HasKey(pi => pi.Id);

            builder.Property(pi => pi.InvoiceId)
                .IsRequired()
                .HasMaxLength(256)
                .HasComment("Unique invoice ID from payment gateway");

            builder.Property(pi => pi.InvoiceKey)
                .IsRequired()
                .HasMaxLength(512)
                .HasComment("Secure invoice key for webhook verification");

            builder.Property(pi => pi.PaymentUrl)
                .IsRequired()
                .HasMaxLength(1024)
                .HasComment("Payment gateway URL for customer transaction");

            builder.Property(pi => pi.ProviderKey)
                .IsRequired()
                .HasMaxLength(512)
                .HasComment("Provider authentication key used to create invoice");

            builder.Property(pi => pi.GatewayTransactionReference)
                .HasMaxLength(256)
                .HasComment("Transaction reference from gateway webhook");

            builder.Property(pi => pi.PaymentMethodId)
                .IsRequired()
                .HasComment("Payment method ID from gateway");

            builder.Property(pi => pi.PaymentProviderName)
                .IsRequired()
                .HasMaxLength(128)
                .HasDefaultValue("Fawaterak")
                .HasComment("Name of payment provider (enables multi-provider support)");

            builder.Property(pi => pi.AmountPaid)
                .HasColumnType("decimal(18,2)")
                .HasComment("Amount actually paid (for partial payments)");

            builder.Property(pi => pi.Status)
                .IsRequired()
                .HasConversion(
                    s => s.ToString(),
                    s => (PaymentInvoiceStatus)Enum.Parse(typeof(PaymentInvoiceStatus), s))
                .HasComment("Current lifecycle status of invoice");

            builder.Property(pi => pi.CreatedAt)
                .IsRequired()
                .HasComment("Timestamp when invoice was created");

            builder.Property(pi => pi.PaidAt)
                .HasComment("Timestamp when payment was confirmed");

            builder.Property(pi => pi.Notes)
                .HasMaxLength(1024)
                .HasComment("Notes about status changes and events");

            builder.HasOne<Order>()
                .WithMany(o => o.PaymentInvoices)
                .HasForeignKey(pi => pi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(pi => pi.OrderId)
                .HasDatabaseName("IX_PaymentInvoices_OrderId")
                .IsUnique(false);

            builder.HasIndex(pi => pi.InvoiceId)
                .HasDatabaseName("IX_PaymentInvoices_InvoiceId")
                .IsUnique(false);

            builder.HasIndex(pi => pi.Status)
                .HasDatabaseName("IX_PaymentInvoices_Status")
                .IsUnique(false);

            builder.HasIndex(pi => new { pi.PaymentProviderName, pi.CreatedAt })
                .HasDatabaseName("IX_PaymentInvoices_Provider_CreatedAt")
                .IsUnique(false);

            builder.ToTable("PaymentInvoices", t =>
            {
                t.HasComment("Payment invoices created with external payment gateways. " +
                    "Maintains audit trail and complete payment reference data for reconciliation.");
            });
        }
    }
}