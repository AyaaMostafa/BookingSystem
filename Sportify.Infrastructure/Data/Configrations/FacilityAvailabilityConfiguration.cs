using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sportify.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Infrastructure.Data.Configrations
{
    public class FacilityAvailabilityConfiguration : IEntityTypeConfiguration<FacilityAvailabillity>
    {
        public void Configure(EntityTypeBuilder<FacilityAvailabillity> builder)
        {
            builder.HasKey(a => a.FacilityAvailabillityId);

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
