using MovieReservation.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Domain.Entities
{
    public class Seat : BaseEntity
    {
        public int HallId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public string RowName { get; set; } = string.Empty;
        public int ColumnNumber { get; set; }
        public string SeatType { get; set; } = "Regular"; // Regular, VIP, Premium

        // Navigation Properties
        public virtual Hall Hall { get; set; } = null!;
        public virtual ICollection<ShowTimeSeat> ShowTimeSeats { get; set; } = new List<ShowTimeSeat>();
    }
}
