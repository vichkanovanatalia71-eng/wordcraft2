using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Configurations;

public class UserDeviceTokenConfiguration : IEntityTypeConfiguration<UserDeviceToken>
{
    public void Configure(EntityTypeBuilder<UserDeviceToken> builder)
    {
        builder
            .HasKey(udt => udt.Id);

        builder
            .Property(udt => udt.Id)
            .HasDefaultValueSql("gen_random_uuid()");

        builder
            .Property(udt => udt.UserId)
            .IsRequired();

        builder
            .Property(udt => udt.Token)
            .IsRequired(false)
            .HasMaxLength(1024);

        builder
            .Property(udt => udt.DeviceId)
            .IsRequired()
            .HasMaxLength(256);

        builder
            .HasIndex(udt => new { udt.UserId, udt.DeviceId })
            .IsUnique();

        builder
            .HasOne(udt => udt.User)
            .WithMany(u => u.UserDeviceTokens)
            .HasForeignKey(udt => udt.UserId);
    }
}