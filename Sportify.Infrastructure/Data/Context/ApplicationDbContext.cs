using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sportify.Domain.Entities;
using System.Security.Principal;

namespace Sportify.Infrastructure.Data.Context
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor)
              : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Facility> Facilities { get; set; }
        public DbSet<FacilityAvailability> FacilityAvailabilities { get; set; }
        public DbSet<FacilityTimeSlot> FacilityTimeSlots { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        private Guid? CurrentTenantId
        {
            get
            {
                if (_httpContextAccessor?.HttpContext == null)
                    return null;

                if (!_httpContextAccessor.HttpContext.User.Identity?.IsAuthenticated ?? true)
                    return null;

                var tenantClaim = _httpContextAccessor.HttpContext.User.FindFirst("tenantId")?.Value;
                return Guid.TryParse(tenantClaim, out var tenantId) ? tenantId : null;
            }
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            var currentTenantId = CurrentTenantId;

            builder.Entity<Tenant>()
                .HasQueryFilter(t => currentTenantId == null || t.TenantId == currentTenantId);

            builder.Entity<ApplicationUser>()
                .HasQueryFilter(u => currentTenantId == null || u.TenantId == currentTenantId);

            builder.Entity<Facility>()
                .HasQueryFilter(f => currentTenantId == null || f.TenantId == currentTenantId);

            builder.Entity<FacilityAvailability>()
                .HasQueryFilter(a => currentTenantId == null || a.Facility.TenantId == currentTenantId);

            builder.Entity<FacilityTimeSlot>()
                .HasQueryFilter(ts => currentTenantId == null || ts.Facility.TenantId == currentTenantId);

            builder.Entity<Booking>()
                .HasQueryFilter(b => currentTenantId == null || b.Facility.TenantId == currentTenantId);

            builder.Entity<Payment>()
                .HasQueryFilter(p => currentTenantId == null || p.Booking.Facility.TenantId == currentTenantId);
        }
    }
}