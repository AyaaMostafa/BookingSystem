using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class FacilityTimeSlot
    {
        public Guid FacilityTimeSlotId { get; set; }
        public TimeOnly StartTime { get; set; }   
        public TimeOnly EndTime { get; set; }
        public bool IsAvailable { get; set; } = true;
        public Guid FacilityId { get; set; }
        public Facility Facility { get; set; }

        public ICollection<Booking> Bookings { get; set; }

        
    }
}
