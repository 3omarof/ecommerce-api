using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Talabat.core.Entites.Chat;

namespace Talabat.Repos.Data.Configurations.Chat
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Id)
                .IsRequired();

            builder.Property(m => m.SenderId)
                .IsRequired();

            builder.Property(m => m.ReceiverId)
                .IsRequired();

            builder.Property(m => m.Content)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(m => m.Timestamp)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(m => m.IsRead)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(m => m.IsSentBySupport)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasOne(m => m.Sender)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();

            builder.HasOne(m => m.Receiver)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();

            builder.HasIndex(m => m.SenderId)
                .HasDatabaseName("IX_Messages_SenderId");

            builder.HasIndex(m => m.ReceiverId)
                .HasDatabaseName("IX_Messages_ReceiverId");

            builder.HasIndex(m => new { m.SenderId, m.ReceiverId })
                .HasDatabaseName("IX_Messages_SenderReceiver");

            builder.HasIndex(m => m.Timestamp)
                .HasDatabaseName("IX_Messages_Timestamp");

            builder.HasIndex(m => m.IsRead)
                .HasDatabaseName("IX_Messages_IsRead");

            builder.HasIndex(m => m.IsSentBySupport)
                .HasDatabaseName("IX_Messages_IsSentBySupport");

            builder.ToTable("Messages", schema: "dbo");
        }
    }
}
