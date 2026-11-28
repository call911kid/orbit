using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orbit.DAL.Models;

namespace Orbit.DAL.Configurations;

public class CareerPageConfiguration : IEntityTypeConfiguration<CareerPage>
{
    public void Configure(EntityTypeBuilder<CareerPage> builder)
    {
        builder.ToTable("CareerPages");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.CompanyName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Url)
            .IsRequired()
            .HasMaxLength(850);

        builder.Property(c => c.Notes)
            .HasMaxLength(1000);

        builder.HasIndex(c => c.Url)
            .IsUnique();

        builder.HasIndex(c => c.LastVisitedAt);

        builder.HasQueryFilter(c => !c.IsDeleted);
    }
}
