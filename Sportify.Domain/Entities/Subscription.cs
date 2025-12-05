using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class Subscription
    {
        public Guid SubscriptionId { get; set; }
        public string PlanName { get; set; }
        public decimal Price { get; set; }
        public int  DurationInMinutes { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Tenant> Tenants { get; set; }
    }
}
