using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class FacilityAvailabillity
    {
        public Guid FacilityAvailabillityId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly OpenTime { get; set; }
        public TimeOnly CloseTime { get; set; }
        public bool IsActive { get; set; } = true;

        public Guid FacilityId { get; set; }
        public Facility Facility { get; set; }


    }
}
