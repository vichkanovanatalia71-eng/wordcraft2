using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Calls;

namespace WordCraft.Data.Configurations;

public class CallHistoryConfiguration : IEntityTypeConfiguration<CallHistory>
{
    public void Configure(EntityTypeBuilder<CallHistory> builder)
    {
        builder
            .HasKey(ch => ch.Id);

        builder
            .Property(ch => ch.UniqueId)
            .IsRequired()
            .HasMaxLength(256); // Assuming a max length for UniqueId

        builder
            .HasIndex(ch => ch.UniqueId)
            .IsUnique();

        builder
            .Property(ch => ch.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("current_timestamp");

        builder
            .Property(ch => ch.Comment)
            .IsRequired(false)
            .HasMaxLength(400);

        builder
            .Property(ch => ch.OrderId)
            .IsRequired(false);

        // Foreign key configurations
        builder
            .HasOne(s => s.RequesterUser)
            .WithMany(m => m.RequesterCallHistories)
            .HasForeignKey(ch => ch.RequesterId);

        builder
            .HasOne(s => s.ReceiverUser)
            .WithMany(m => m.ReceiverCallHistories)
            .HasForeignKey(ch => ch.ReceiverId);

        builder
            .HasOne(s => s.GuestUser)
            .WithMany(m => m.GuestCallHistories)
            .HasForeignKey(ch => ch.GuestId);
        
        builder
            .HasOne(s => s.Order)
            .WithMany(s => s.CallHistory)
            .HasForeignKey(ch => ch.OrderId);
    }
}