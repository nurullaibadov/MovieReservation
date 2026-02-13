using MovieReservation.Application.DTOs.Payment;
using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.DTOs.Booking
{
    public class BookingDetailsDto
    {
        public int Id { get; set; }
        public string BookingNumber { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public int ShowTimeId { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string MoviePosterUrl { get; set; } = string.Empty;
        public string TheaterName { get; set; } = string.Empty;
        public string TheaterAddress { get; set; } = string.Empty;
        public string HallName { get; set; } = string.Empty;
        public DateTime ShowTime { get; set; }
        public DateTime BookingDate { get; set; }
        public int TotalSeats { get; set; }
        public decimal TotalAmount { get; set; }
        public BookingStatus Status { get; set; }
        public string? CancellationReason { get; set; }
        public DateTime? CancellationDate { get; set; }
        public List<BookingSeatDto> Seats { get; set; } = new List<BookingSeatDto>();
        public PaymentDto? Payment { get; set; }
    }

    public class BookingSeatDto
    {
        public string SeatNumber { get; set; } = string.Empty;
        public string RowName { get; set; } = string.Empty;
        public int ColumnNumber { get; set; }
        public decimal Price { get; set; }
    }
}
