using MovieReservation.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Domain.Entities
{
    public class BookingSeat : BaseEntity
    {
        public int BookingId { get; set; }
        public int ShowTimeSeatId { get; set; }
        public decimal Price { get; set; }

        // Navigation Properties
        public virtual Booking Booking { get; set; } = null!;
        public virtual ShowTimeSeat ShowTimeSeat { get; set; } = null!;
    }
}
