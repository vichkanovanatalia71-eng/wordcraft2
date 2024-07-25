using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WordCraft.Data.Models.Companies;

namespace WordCraft.Data.Configurations;

public class CompanyWorkTimeConfiguration : IEntityTypeConfiguration<CompanyWorkTime>
{
    public void Configure(EntityTypeBuilder<CompanyWorkTime> builder)
    {
        builder.HasKey(cwt => cwt.Id);

        builder.Property(cwt => cwt.Id)
            .ValueGeneratedOnAdd();

        builder.Property(cwt => cwt.CompanyId)
            .IsRequired();

        builder.Property(cwt => cwt.TimeStart)
            .IsRequired();

        builder.Property(cwt => cwt.TimeEnd)
            .IsRequired();

        builder.Property(cwt => cwt.DayOfTheWeek)
            .IsRequired();

        builder.HasOne(cwt => cwt.Company)
            .WithMany(c => c.CompanyWorkTimes)
            .HasForeignKey(cwt => cwt.CompanyId);
        
        builder.HasIndex(cwt => new { cwt.CompanyId, cwt.DayOfTheWeek })
            .IsUnique();
    }
}
