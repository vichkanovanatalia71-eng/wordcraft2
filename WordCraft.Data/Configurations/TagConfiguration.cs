using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Tags;

namespace WordCraft.Data.Configurations;

public class TagConfiguration : IEntityTypeConfiguration<WcTag>
{
    public void Configure(EntityTypeBuilder<WcTag> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .ValueGeneratedOnAdd()
            .HasIdentityOptions(startValue: 1000, incrementBy: 1);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(t => t.Name)
            .IsUnique();

        builder.HasMany(t => t.CompanyTags)
            .WithOne(ct => ct.Tag)
            .HasForeignKey(ct => ct.TagId);
    }
}
