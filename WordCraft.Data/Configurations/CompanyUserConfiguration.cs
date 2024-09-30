using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Companies;

namespace WordCraft.Data.Configurations;

public class CompanyUserConfiguration : IEntityTypeConfiguration<CompanyUser>
{
    public void Configure(EntityTypeBuilder<CompanyUser> builder)
    {
        builder.HasKey(cu => cu.Id);

        builder.Property(cu => cu.Id)
            .ValueGeneratedOnAdd();

        builder.Property(cu => cu.UserId)
            .IsRequired();

        builder.Property(cu => cu.CompanyId)
            .IsRequired();

        builder.Property(cu => cu.IsResponsible)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasOne(cu => cu.User)
            .WithMany(u => u.CompanyUsers)
            .HasForeignKey(cu => cu.UserId);

        builder.HasOne(cu => cu.Company)
            .WithMany(c => c.CompanyUsers)
            .HasForeignKey(cu => cu.CompanyId);
    }
}