using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Plans;

namespace WordCraft.Data.Configurations;

public class PlanRequestConfiguration : IEntityTypeConfiguration<PlanRequest>
{
    public void Configure(EntityTypeBuilder<PlanRequest> builder)
    {
        builder.HasKey(pr => pr.Id);

        builder.Property(pr => pr.Id)
            .ValueGeneratedOnAdd()
            .HasDefaultValueSql("gen_random_uuid()");

        builder.Property(pr => pr.UserName)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(pr => pr.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(pr => pr.Phone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(pr => pr.Name)
            .IsRequired()
            .HasMaxLength(256);
        
        builder
            .Property(u => u.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("current_timestamp");

        builder.Property(pr => pr.Edrpou)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(pr => pr.DirectorPosition)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(pr => pr.IBAN)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(pr => pr.PlanId)
            .IsRequired();
    }
}