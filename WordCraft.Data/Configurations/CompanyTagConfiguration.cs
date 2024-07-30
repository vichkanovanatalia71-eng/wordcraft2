using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Tags;

namespace WordCraft.Data.Configurations;

public class CompanyTagConfiguration : IEntityTypeConfiguration<CompanyTag>
{
    public void Configure(EntityTypeBuilder<CompanyTag> builder)
    {
        builder.HasKey(ct => new { ct.CompanyId, ct.TagId });

        builder.HasOne(ct => ct.Company)
            .WithMany(c => c.CompanyTags)
            .HasForeignKey(ct => ct.CompanyId);

        builder.HasOne(ct => ct.Tag)
            .WithMany(t => t.CompanyTags)
            .HasForeignKey(ct => ct.TagId);
    }
}