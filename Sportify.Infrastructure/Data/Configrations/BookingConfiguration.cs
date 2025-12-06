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
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.HasKey(b => b.BookingId);

            builder.Property(b => b.TotalAmount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(b => b.status)
                   .IsRequired()
                   .HasMaxLength(50)
                   .HasDefaultValue("Pending");

            builder.HasOne(b => b.User)
                   .WithMany(u => u.Bookings)
                   .HasForeignKey(b => b.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Facility)
                   .WithMany(f => f.Bookings)
                   .HasForeignKey(b => b.FacilityId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.TimeSlot)
                   .WithMany(ts => ts.Bookings)
                   .HasForeignKey(b => b.TimeSlotId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Guest)
                   .WithMany(g => g.Bookings)
                   .HasForeignKey(b => b.GuestId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(b => new { b.FacilityId, b.TimeSlotId, b.BookingDate });
        }
   
    }
}
