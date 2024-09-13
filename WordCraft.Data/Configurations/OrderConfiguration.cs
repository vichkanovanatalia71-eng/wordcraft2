using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Orders;

namespace WordCraft.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder
            .HasKey(o => o.Id);
        
        builder
            .Property(u => u.Id)
            .ValueGeneratedOnAdd()
            .HasIdentityOptions(startValue: 1000, incrementBy: 1);
        
        builder
            .Property(o => o.OrderDate)
            .IsRequired();
        
        builder
            .Property(o => o.Comment)
            .HasMaxLength(1000)
            .IsRequired(false);
        
        builder
            .Property(o => o.IsArchived)
            .IsRequired()
            .HasComputedColumnSql("calculate_is_archived(\"OrderDate\")", stored: true);
        
        builder
            .Property(o => o.IsManuallyArchived)
            .IsRequired()
            .HasDefaultValue(false);

        builder
            .HasOne(o => o.User)
            .WithMany(u => u.UserOrders)
            .HasForeignKey(o => o.UserId)
            .HasPrincipalKey(r => r.Id);

        builder
            .HasOne(o => o.Translator)
            .WithMany(u => u.TranslatorOrders)
            .HasForeignKey(o => o.TranslatorId)
            .HasPrincipalKey(r => r.Id);
    }
}