using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.DTOs.Booking
{
    public class CreateBookingDto
    {
        [Required(ErrorMessage = "ShowTime ID is required")]
        public int ShowTimeId { get; set; }

        [Required(ErrorMessage = "Seat IDs are required")]
        [MinLength(1, ErrorMessage = "At least one seat must be selected")]
        public List<int> ShowTimeSeatIds { get; set; } = new List<int>();
    }
}
