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
    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.HasKey(s => s.SubscriptionId);

            builder.Property(s => s.PlanName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(s => s.Price)
                   .HasColumnType("decimal(18,2)");

            builder.Property(s => s.DurationInMinutes)
                   .IsRequired();

            builder.HasIndex(s => s.PlanName)
                   .IsUnique();
        }
    }
}
