using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Domain.Enums
{
    public enum SeatStatus
    {
        Available = 1,
        Reserved = 2,
        Booked = 3,
        Blocked = 4
    }
}
