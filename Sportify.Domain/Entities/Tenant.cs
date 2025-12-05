using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class Tenant
    {
        public Guid TenantId { get; set; }
        public string TenantName { get; set; }
        public string Logo { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Street { get; set; }
        public Guid SubscriptionId { get; set; }
        public string SubscriptionStatus { get; set; }
        public Guid AdminUserId { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow'

        public ICollection<ApplicationUser> Users { get; set; }
        public ICollection<Facility> Facilities { get; set; }
        public ICollection<Subscription> Subscriptions { get; set; }


    }
}
