using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.DTOs.ShowTime
{
    public class ShowTimeDetailsDto
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string MoviePosterUrl { get; set; } = string.Empty;
        public int HallId { get; set; }
        public string HallName { get; set; } = string.Empty;
        public string TheaterName { get; set; } = string.Empty;
        public string TheaterAddress { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal BasePrice { get; set; }
        public int AvailableSeats { get; set; }
        public int TotalSeats { get; set; }
        public List<SeatDto> Seats { get; set; } = new List<SeatDto>();
    }
}
