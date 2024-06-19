using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Files;

namespace WordCraft.Data.Configurations;

public class UserFileConfiguration : IEntityTypeConfiguration<UserFile>
{
    public void Configure(EntityTypeBuilder<UserFile> builder)
    {
        builder
            .HasKey(u => u.Id);
        builder
            .Property(u => u.Id)
            .ValueGeneratedOnAdd();
        builder
            .Property(u => u.UserId)
            .IsRequired(false);
        builder
            .Property(u => u.Key)
            .HasMaxLength(512);
        builder
            .Property(u => u.ContentType)
            .HasMaxLength(64);
        builder
            .Property(u => u.FileType)
            .HasMaxLength(64);
        builder
            .Property(u => u.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("current_timestamp");

        builder
            .HasOne(u => u.User)
            .WithMany(u => u.UserFiles)
            .HasForeignKey(u => u.UserId)
            .HasPrincipalKey(s => s.UserId);
    }
}
