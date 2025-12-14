using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class Booking
    {
        public Guid BookingId { get; set; }
        public Guid UserId { get; set; }
        public ApplicationUser User { get; set; }
        public Guid FacilityId { get; set; }
        public Facility Facility { get; set; }
        public Guid TimeSlotId { get; set; }
        public FacilityTimeSlot TimeSlot { get; set; }
        public Guid GuestId { get; set; }
        public Guest Guest { get; set; }
        public DateTime BookingDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string status {  get; set; }
        public string TenantId { get; set; }

        public ICollection<Payment> Payments { get; set; } 
        
    }
}
