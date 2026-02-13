using AutoMapper;
using MovieReservation.Application.DTOs.Booking;
using MovieReservation.Application.DTOs.Common;
using MovieReservation.Application.Interfaces.Repositories;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<ServiceResponse<BookingDto>> CreateBookingAsync(string userId, CreateBookingDto createBookingDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // Validate showtime
                var showTime = await _unitOfWork.ShowTimes.GetShowTimeWithSeatsAsync(createBookingDto.ShowTimeId);
                if (showTime == null)
                {
                    return ServiceResponse<BookingDto>.FailureResponse("ShowTime not found");
                }

                if (showTime.StartTime <= DateTime.UtcNow)
                {
                    return ServiceResponse<BookingDto>.FailureResponse("Cannot book past showtimes");
                }

                // Validate seats availability
                var requestedSeats = showTime.ShowTimeSeats
                    .Where(sts => createBookingDto.ShowTimeSeatIds.Contains(sts.Id))
                    .ToList();

                if (requestedSeats.Count != createBookingDto.ShowTimeSeatIds.Count)
                {
                    return ServiceResponse<BookingDto>.FailureResponse("Some seats not found");
                }

                var unavailableSeats = requestedSeats.Where(s => s.Status != SeatStatus.Available).ToList();
                if (unavailableSeats.Any())
                {
                    return ServiceResponse<BookingDto>.FailureResponse("Some seats are not available");
                }

                // Calculate total amount
                var totalAmount = requestedSeats.Sum(s => s.Price);

                // Generate booking number
                var bookingNumber = await _unitOfWork.Bookings.GenerateBookingNumberAsync();

                // Create booking
                var booking = new Booking
                {
                    BookingNumber = bookingNumber,
                    UserId = userId,
                    ShowTimeId = createBookingDto.ShowTimeId,
                    BookingDate = DateTime.UtcNow,
                    TotalSeats = requestedSeats.Count,
                    TotalAmount = totalAmount,
                    Status = BookingStatus.Pending
                };

                await _unitOfWork.Bookings.AddAsync(booking);
                await _unitOfWork.SaveChangesAsync();

                // Create booking seats
                var bookingSeats = requestedSeats.Select(seat => new BookingSeat
                {
                    BookingId = booking.Id,
                    ShowTimeSeatId = seat.Id,
                    Price = seat.Price
                }).ToList();

                await _unitOfWork.BookingSeats.AddRangeAsync(bookingSeats);

                // Update seat status to Reserved
                foreach (var seat in requestedSeats)
                {
                    await _unitOfWork.ShowTimeSeats.UpdateSeatStatusAsync(seat.Id, SeatStatus.Reserved);
                }

                // Update available seats count
                showTime.AvailableSeats -= requestedSeats.Count;
                await _unitOfWork.ShowTimes.UpdateAsync(showTime);

                await _unitOfWork.CommitTransactionAsync();

                // Load full booking details
                var createdBooking = await _unitOfWork.Bookings.GetBookingWithDetailsAsync(booking.Id);
                var bookingDto = _mapper.Map<BookingDto>(createdBooking);

                return ServiceResponse<BookingDto>.SuccessResponse(bookingDto, "Booking created successfully. Please complete payment.");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return ServiceResponse<BookingDto>.FailureResponse($"Booking creation failed: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<BookingDto>> GetBookingByIdAsync(int id)
        {
            var booking = await _unitOfWork.Bookings.GetBookingWithDetailsAsync(id);
            if (booking == null)
            {
                return ServiceResponse<BookingDto>.FailureResponse("Booking not found");
            }

            var bookingDto = _mapper.Map<BookingDto>(booking);
            return ServiceResponse<BookingDto>.SuccessResponse(bookingDto);
        }

        public async Task<ServiceResponse<BookingDto>> GetBookingByNumberAsync(string bookingNumber)
        {
            var booking = await _unitOfWork.Bookings.GetBookingByNumberAsync(bookingNumber);
            if (booking == null)
            {
                return ServiceResponse<BookingDto>.FailureResponse("Booking not found");
            }

            var bookingDto = _mapper.Map<BookingDto>(booking);
            return ServiceResponse<BookingDto>.SuccessResponse(bookingDto);
        }

        public async Task<ServiceResponse<IEnumerable<BookingDto>>> GetUserBookingsAsync(string userId)
        {
            var bookings = await _unitOfWork.Bookings.GetBookingsByUserAsync(userId);
            var bookingDtos = _mapper.Map<IEnumerable<BookingDto>>(bookings);
            return ServiceResponse<IEnumerable<BookingDto>>.SuccessResponse(bookingDtos);
        }

        public async Task<ServiceResponse<BookingDetailsDto>> GetBookingDetailsAsync(int id)
        {
            var booking = await _unitOfWork.Bookings.GetBookingWithDetailsAsync(id);
            if (booking == null)
            {
                return ServiceResponse<BookingDetailsDto>.FailureResponse("Booking not found");
            }

            var bookingDetailsDto = _mapper.Map<BookingDetailsDto>(booking);
            return ServiceResponse<BookingDetailsDto>.SuccessResponse(bookingDetailsDto);
        }

        public async Task<ServiceResponse<bool>> CancelBookingAsync(int id, string userId, string? reason)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var booking = await _unitOfWork.Bookings.GetBookingWithDetailsAsync(id);
                if (booking == null)
                {
                    return ServiceResponse<bool>.FailureResponse("Booking not found");
                }

                if (booking.UserId != userId)
                {
                    return ServiceResponse<bool>.FailureResponse("Unauthorized to cancel this booking");
                }

                if (booking.Status == BookingStatus.Cancelled)
                {
                    return ServiceResponse<bool>.FailureResponse("Booking already cancelled");
                }

                if (booking.Status == BookingStatus.Completed)
                {
                    return ServiceResponse<bool>.FailureResponse("Cannot cancel completed booking");
                }

                // Check if showtime hasn't started yet
                if (booking.ShowTime.StartTime <= DateTime.UtcNow)
                {
                    return ServiceResponse<bool>.FailureResponse("Cannot cancel booking for past showtimes");
                }

                // Update booking status
                booking.Status = BookingStatus.Cancelled;
                booking.CancellationReason = reason;
                booking.CancellationDate = DateTime.UtcNow;
                await _unitOfWork.Bookings.UpdateAsync(booking);

                // Release seats
                var bookingSeats = await _unitOfWork.BookingSeats.GetSeatsByBookingAsync(id);
                foreach (var bookingSeat in bookingSeats)
                {
                    await _unitOfWork.ShowTimeSeats.UpdateSeatStatusAsync(
                        bookingSeat.ShowTimeSeatId,
                        SeatStatus.Available);
                }

                // Update available seats count
                var showTime = await _unitOfWork.ShowTimes.GetByIdAsync(booking.ShowTimeId);
                if (showTime != null)
                {
                    showTime.AvailableSeats += booking.TotalSeats;
                    await _unitOfWork.ShowTimes.UpdateAsync(showTime);
                }

                await _unitOfWork.CommitTransactionAsync();

                // Send cancellation email
                await _emailService.SendBookingCancellationAsync(booking.User.Email!, booking.BookingNumber);

                return ServiceResponse<bool>.SuccessResponse(true, "Booking cancelled successfully");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return ServiceResponse<bool>.FailureResponse($"Cancellation failed: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<bool>> ConfirmBookingAsync(int id)
        {
            var booking = await _unitOfWork.Bookings.GetBookingWithDetailsAsync(id);
            if (booking == null)
            {
                return ServiceResponse<bool>.FailureResponse("Booking not found");
            }

            if (booking.Status != BookingStatus.Pending)
            {
                return ServiceResponse<bool>.FailureResponse("Only pending bookings can be confirmed");
            }

            booking.Status = BookingStatus.Confirmed;
            await _unitOfWork.Bookings.UpdateAsync(booking);

            // Update seat status to Booked
            var bookingSeats = await _unitOfWork.BookingSeats.GetSeatsByBookingAsync(id);
            foreach (var bookingSeat in bookingSeats)
            {
                await _unitOfWork.ShowTimeSeats.UpdateSeatStatusAsync(
                    bookingSeat.ShowTimeSeatId,
                    SeatStatus.Booked);
            }

            await _unitOfWork.SaveChangesAsync();

            // Send confirmation email
            await _emailService.SendBookingConfirmationAsync(
                booking.User.Email!,
                booking.BookingNumber,
                booking.TotalAmount);

            return ServiceResponse<bool>.SuccessResponse(true, "Booking confirmed successfully");
        }

        public async Task<ServiceResponse<IEnumerable<BookingDto>>> GetBookingsByShowTimeAsync(int showTimeId)
        {
            var bookings = await _unitOfWork.Bookings.GetBookingsByShowTimeAsync(showTimeId);
            var bookingDtos = _mapper.Map<IEnumerable<BookingDto>>(bookings);
            return ServiceResponse<IEnumerable<BookingDto>>.SuccessResponse(bookingDtos);
        }
    }
}
