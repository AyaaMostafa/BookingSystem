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
    public class GuestConfiguration : IEntityTypeConfiguration<Guest>
    {
        public void Configure(EntityTypeBuilder<Guest> builder)
        {
            builder.HasKey(g => g.GuestId);

            builder.Property(g => g.FullName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(g => g.Email)
                   .IsRequired()
                   .HasMaxLength(256);

            builder.Property(g => g.Phone)
                   .HasMaxLength(20);

            builder.HasIndex(g => g.Email)
                   .IsUnique();
        }
    }
}
