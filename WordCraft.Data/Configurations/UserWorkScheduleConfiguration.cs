using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.WorkSchedule;

namespace WordCraft.Data.Configurations;

public class UserWorkScheduleConfiguration : IEntityTypeConfiguration<UserWorkSchedule>
{
    public void Configure(EntityTypeBuilder<UserWorkSchedule> builder)
    {
        builder
            .HasKey(r => r.Id);
        builder
            .Property(u => u.Id)
            .ValueGeneratedOnAdd();


        builder
            .Property(u => u.StartAt)
            .IsRequired();
        builder
            .Property(u => u.FinishAt)
            .IsRequired();
    }
}