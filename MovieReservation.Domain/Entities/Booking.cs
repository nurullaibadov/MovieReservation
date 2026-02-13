using MovieReservation.Domain.Common;
using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Domain.Entities
{
    public class Booking : BaseEntity
    {
        public string BookingNumber { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public int ShowTimeId { get; set; }
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public int TotalSeats { get; set; }
        public decimal TotalAmount { get; set; }
        public BookingStatus Status { get; set; }
        public string? CancellationReason { get; set; }
        public DateTime? CancellationDate { get; set; }

        // Navigation Properties
        public virtual ApplicationUser User { get; set; } = null!;
        public virtual ShowTime ShowTime { get; set; } = null!;
        public virtual ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
        public virtual Payment? Payment { get; set; }
    }
}
