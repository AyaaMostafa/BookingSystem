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
    public class FacilityTimeSlotConfiguration : IEntityTypeConfiguration<FacilityTimeSlot>
    {
        public void Configure(EntityTypeBuilder<FacilityTimeSlot> builder)
        {
            builder.HasKey(ts => ts.FacilityTimeSlotId);

            builder.Property(ts => ts.StartTime)
                   .IsRequired();

            builder.Property(ts => ts.EndTime)
                   .IsRequired();

            builder.HasOne(ts => ts.Facility)
                   .WithMany(f => f.FacilityTimeSlots)
                   .HasForeignKey(ts => ts.FacilityId)
                   .OnDelete(DeleteBehavior.Cascade);

            // prevent overlapping slots per facility
            builder.HasIndex(ts => new { ts.FacilityId, ts.StartTime, ts.EndTime });
        }
    }
}
