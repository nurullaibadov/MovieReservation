using MovieReservation.Application.DTOs.Booking;
using MovieReservation.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Services
{
    public interface IBookingService
    {
        Task<ServiceResponse<BookingDto>> CreateBookingAsync(string userId, CreateBookingDto createBookingDto);
        Task<ServiceResponse<BookingDto>> GetBookingByIdAsync(int id);
        Task<ServiceResponse<BookingDto>> GetBookingByNumberAsync(string bookingNumber);
        Task<ServiceResponse<IEnumerable<BookingDto>>> GetUserBookingsAsync(string userId);
        Task<ServiceResponse<BookingDetailsDto>> GetBookingDetailsAsync(int id);
        Task<ServiceResponse<bool>> CancelBookingAsync(int id, string userId, string? reason);
        Task<ServiceResponse<bool>> ConfirmBookingAsync(int id);
        Task<ServiceResponse<IEnumerable<BookingDto>>> GetBookingsByShowTimeAsync(int showTimeId);
    }
}
