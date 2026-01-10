using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;


namespace Sportify.Infrastructure.Data.Configrations
{
    public class FacilityAvailabilityConfiguration : IEntityTypeConfiguration<FacilityAvailability>
    {
        public void Configure(EntityTypeBuilder<FacilityAvailability> builder)
        {
            builder.HasKey(a => a.FacilityAvailabilityId);

            builder.Property(a => a.DayOfWeek)
                   .HasConversion<int>();

            builder.HasOne(a => a.Facility)
                   .WithMany(f => f.Availabilities)
                   .HasForeignKey(a => a.FacilityId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(a => new { a.FacilityId, a.DayOfWeek })
                   .IsUnique();
        }
    }
}
