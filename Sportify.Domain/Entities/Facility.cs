using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class Facility
    {
        public Guid FacilityId { get; set; }
        public string FacilityName { get; set; }
        public string FacilityType { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int SlotDurationInMinutes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public Guid TenantId { get; set; }
        public Tenant Tenant { get; set; }

        public ICollection<FacilityAvailabillity> Availabilities { get; set; }
        public ICollection<FacilityTimeSlot>  FacilityTimeSlots { get; set; }
        public ICollection<Booking>   Bookings { get; set; }

    }
}
