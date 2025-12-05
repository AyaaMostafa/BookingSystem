using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sportify.Domain.Entities
{
    public class Payment
    {
        public Guid PaymentId {  get; set; }
        public Guid BookingId {  get; set; }
        public Booking Booking { get; set; }
        public decimal AmountPaid { get; set;}
        public string PaymentMethod { get; set;} //cash/visa/wallet
        public string Status { get; set;} //success/failed/refunded
        public string TransactionId { get; set;}
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
