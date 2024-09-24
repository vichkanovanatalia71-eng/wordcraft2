using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Notifications;

namespace WordCraft.Data.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder
            .HasKey(n => n.Id);
        builder
            .Property(n => n.Id)
            .HasDefaultValueSql("gen_random_uuid()");
        builder.Property(n => n.Name)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(n => n.Message)
            .IsRequired()
            .HasMaxLength(1024);
        builder
            .Property(n => n.SendTime)
            .IsRequired();
        builder
            .Property(n => n.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("current_timestamp");
        builder
            .Property(n => n.StartDate)
            .IsRequired();
        builder
            .Property(n => n.IsRecurring)
            .IsRequired()
            .HasDefaultValue(false);
        builder
            .Property(n => n.IsArchived)
            .IsRequired()
            .HasDefaultValue(false);
    }
}
