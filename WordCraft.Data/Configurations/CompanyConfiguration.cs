using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Companies;

namespace WordCraft.Data.Configurations;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.HasKey(c => c.Id);

        builder
            .Property(u => u.Id)
            .ValueGeneratedOnAdd()
            .HasIdentityOptions(startValue: 1000, incrementBy: 1);

        builder.Property(c => c.OwnerId)
            .IsRequired();

        builder.HasOne(c => c.Owner)
            .WithOne()
            .HasForeignKey<Company>(c => c.OwnerId);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Edrpou)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.DirectorUserName)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(c => c.DirectorPosition)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.IBAN)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.Website)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(c => c.InviteToken)
            .IsRequired()
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(c => c.CallToken)
            .IsRequired()
            .HasDefaultValueSql("gen_random_uuid()");
        
        builder.HasMany(c => c.CompanyWorkTimes)
            .WithOne(cwt => cwt.Company)
            .HasForeignKey(cwt => cwt.CompanyId);
        
        builder.HasMany(c => c.CompanyTags)
            .WithOne(ct => ct.Company)
            .HasForeignKey(ct => ct.CompanyId);
    }
}