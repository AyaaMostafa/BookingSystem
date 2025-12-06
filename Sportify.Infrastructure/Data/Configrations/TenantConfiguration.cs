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
    public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
    {
        public void Configure(EntityTypeBuilder<Tenant> builder)
        {
            builder.HasKey(t => t.TenantId);

            builder.Property(t => t.TenantName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.HasIndex(t => t.TenantName)
                   .IsUnique();

            builder.Property(t => t.City).HasMaxLength(100);
            builder.Property(t => t.State).HasMaxLength(100);
            builder.Property(t => t.Street).HasMaxLength(300);

            builder.Property(t => t.SubscriptionStatus)
                   .HasMaxLength(50)
                   .HasDefaultValue("Active");

            builder.HasOne(t => t.Subscription)          
                   .WithMany(s => s.Tenants)              
                   .HasForeignKey(t => t.SubscriptionId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
