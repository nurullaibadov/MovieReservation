using MovieReservation.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Domain.Entities
{
    public class Hall : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public int TheaterId { get; set; }
        public int TotalSeats { get; set; }
        public int Rows { get; set; }
        public int SeatsPerRow { get; set; }

        // Navigation Properties
        public virtual Theater Theater { get; set; } = null!;
        public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();
        public virtual ICollection<ShowTime> ShowTimes { get; set; } = new List<ShowTime>();
    }
}
