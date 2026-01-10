using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class Guest 
    {
        public Guid GuestId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    }
}
