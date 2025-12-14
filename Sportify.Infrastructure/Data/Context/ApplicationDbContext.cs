using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;

namespace Sportify.Infrastructure.Data.Context
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Facility> Facilities { get; set; }
        public DbSet<FacilityAvailabillity> FacilityAvailabilities { get; set; }
        public DbSet<FacilityTimeSlot> FacilityTimeSlots { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            /**************************************************************
               Important for Identity — if the base method is not called, 
               the default Identity configurations will not be applied 
            ***************************************************************/
            base.OnModelCreating(builder);   

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
