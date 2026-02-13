using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.DTOs.ShowTime
{
    public class SeatDto
    {
        public int Id { get; set; }
        public int ShowTimeSeatId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public string RowName { get; set; } = string.Empty;
        public int ColumnNumber { get; set; }
        public string SeatType { get; set; } = string.Empty;
        public SeatStatus Status { get; set; }
        public decimal Price { get; set; }
    }
}
