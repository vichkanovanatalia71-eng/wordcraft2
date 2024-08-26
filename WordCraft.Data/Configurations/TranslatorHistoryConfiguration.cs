using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Configurations;

public class TranslatorHistoryConfiguration : IEntityTypeConfiguration<TranslatorHistory>
{
    public void Configure(EntityTypeBuilder<TranslatorHistory> builder)
    {
        builder
            .HasKey(th => th.Id); // Primary key

        builder
            .Property(th => th.Id)
            .HasDefaultValueSql("gen_random_uuid()"); // Generate UUID by default

        builder
            .Property(th => th.IsWorking)
            .IsRequired(); // Required field

        builder
            .Property(th => th.TimeChanged)
            .IsRequired()
            .HasDefaultValueSql("current_timestamp"); // Default to current timestamp

        builder
            .Property(th => th.Comment)
            .HasMaxLength(512)
            .IsRequired(false); // Optional field with max length 512

        builder
            .HasOne(th => th.User)
            .WithMany(u => u.TranslatorHistories)
            .HasForeignKey(th => th.UserId); // Foreign key to User table
    }
}