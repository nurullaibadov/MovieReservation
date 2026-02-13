using MovieReservation.Domain.Common;
using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Domain.Entities
{
    public class ShowTimeSeat : BaseEntity
    {
        public int ShowTimeId { get; set; }
        public int SeatId { get; set; }
        public SeatStatus Status { get; set; }
        public decimal Price { get; set; }

        // Navigation Properties
        public virtual ShowTime ShowTime { get; set; } = null!;
        public virtual Seat Seat { get; set; } = null!;
        public virtual ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
    }
}
