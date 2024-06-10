using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder
            .HasKey(r => r.Id);
        builder
            .Property(r => r.Id)
            .ValueGeneratedOnAdd();
        builder
            .Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(256);
        builder
            .Property(r => r.Description)
            .IsRequired(false)
            .HasMaxLength(1024);
    }
}
