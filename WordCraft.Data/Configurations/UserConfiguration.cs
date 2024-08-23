using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Companies;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder
            .HasKey(u => u.Id);
        builder
            .Property(u => u.Id)
            .HasDefaultValueSql("gen_random_uuid()");
        builder
            .Property(u => u.UserId)
            .ValueGeneratedOnAdd();
        builder
            .HasAlternateKey(u => u.UserId);
        builder
            .HasIndex(u => u.Email)
            .IsUnique();
        builder
            .Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);
        builder
            .Property(u => u.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("current_timestamp");
        builder
            .Property(u => u.AvatarUrl)
            .IsRequired(false)
            .HasMaxLength(256);
        builder
            .Property(u => u.EmailConfirmed)
            .IsRequired()
            .HasDefaultValue(0);
        builder
            .Property(u => u.Disabled)
            .IsRequired()
            .HasDefaultValue(0);
        builder
            .Property(u => u.DisabledAt)
            .IsRequired(false);
        builder
            .Property(u => u.PlanId)
            .IsRequired(false);
        builder
            .Property(u => u.OtpExpiredAt)
            .IsRequired(false);
        builder
            .Property(u => u.UserName)
            .IsRequired()
            .HasMaxLength(256);
        builder
            .Property(u => u.Password)
            .IsRequired(false)
            .HasMaxLength(1024);
        builder
            .Property(u => u.RefreshToken)
            .IsRequired(false)
            .HasMaxLength(1024);
        builder
            .Property(u => u.Phone)
            .IsRequired(false)
            .HasMaxLength(13);
        builder
            .Property(u => u.Otp)
            .IsRequired(false)
            .HasMaxLength(5);
        builder
            .Property(u => u.DisabledAt)
            .IsRequired(false);
        builder
            .Property(u => u.Comment)
            .IsRequired(false)
            .HasMaxLength(1024);
        builder
            .Property(u => u.ContractNumber)
            .IsRequired(false)
            .HasMaxLength(50);
        
        builder
            .HasMany(u => u.UserWorkSchedule)
            .WithOne(u => u.User)
            .HasForeignKey(u => u.UserId)
            .HasPrincipalKey(r => r.UserId);
        
        builder.HasOne(u => u.Company)
            .WithOne(c => c.Owner)
            .HasForeignKey<Company>(c => c.OwnerId);

        builder.HasMany(u => u.CompanyUsers)
            .WithOne(cu => cu.User)
            .HasForeignKey(cu => cu.UserId);
    }
}
