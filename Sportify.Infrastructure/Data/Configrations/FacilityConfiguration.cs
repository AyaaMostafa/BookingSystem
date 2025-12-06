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
    public class FacilityConfiguration : IEntityTypeConfiguration<Facility>
    {
        public void Configure(EntityTypeBuilder<Facility> builder)
        {
            builder.HasKey(f => f.FacilityId);

            builder.Property(f => f.FacilityName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(f => f.FacilityType)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(f => f.Price)
                   .HasColumnType("decimal(18,2)");

            builder.Property(f => f.Description)
                   .HasMaxLength(1000);

            builder.Property(f => f.ImageUrl)
                   .HasMaxLength(500);

            builder.HasOne(f => f.Tenant)
                   .WithMany(t => t.Facilities)
                   .HasForeignKey(f => f.TenantId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
