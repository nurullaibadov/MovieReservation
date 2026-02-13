using AutoMapper;
using MovieReservation.Application.DTOs.Common;
using MovieReservation.Application.DTOs.ShowTime;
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
    public class ShowTimeService : IShowTimeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ShowTimeService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ServiceResponse<ShowTimeDto>> GetShowTimeByIdAsync(int id)
        {
            var showTime = await _unitOfWork.ShowTimes.GetByIdAsync(id);
            if (showTime == null)
            {
                return ServiceResponse<ShowTimeDto>.FailureResponse("ShowTime not found");
            }

            var showTimeDto = _mapper.Map<ShowTimeDto>(showTime);
            return ServiceResponse<ShowTimeDto>.SuccessResponse(showTimeDto);
        }

        public async Task<ServiceResponse<IEnumerable<ShowTimeDto>>> GetShowTimesByMovieAsync(int movieId)
        {
            var showTimes = await _unitOfWork.ShowTimes.GetShowTimesByMovieAsync(movieId);
            var showTimeDtos = _mapper.Map<IEnumerable<ShowTimeDto>>(showTimes);
            return ServiceResponse<IEnumerable<ShowTimeDto>>.SuccessResponse(showTimeDtos);
        }

        public async Task<ServiceResponse<IEnumerable<ShowTimeDto>>> GetShowTimesByDateAsync(DateTime date)
        {
            var showTimes = await _unitOfWork.ShowTimes.GetShowTimesByDateAsync(date);
            var showTimeDtos = _mapper.Map<IEnumerable<ShowTimeDto>>(showTimes);
            return ServiceResponse<IEnumerable<ShowTimeDto>>.SuccessResponse(showTimeDtos);
        }

        public async Task<ServiceResponse<IEnumerable<ShowTimeDto>>> GetShowTimesByMovieAndDateAsync(int movieId, DateTime date)
        {
            var showTimes = await _unitOfWork.ShowTimes.GetShowTimesByMovieAndDateAsync(movieId, date);
            var showTimeDtos = _mapper.Map<IEnumerable<ShowTimeDto>>(showTimes);
            return ServiceResponse<IEnumerable<ShowTimeDto>>.SuccessResponse(showTimeDtos);
        }

        public async Task<ServiceResponse<ShowTimeDetailsDto>> GetShowTimeDetailsAsync(int id)
        {
            var showTime = await _unitOfWork.ShowTimes.GetShowTimeWithSeatsAsync(id);
            if (showTime == null)
            {
                return ServiceResponse<ShowTimeDetailsDto>.FailureResponse("ShowTime not found");
            }

            var showTimeDetailsDto = _mapper.Map<ShowTimeDetailsDto>(showTime);
            return ServiceResponse<ShowTimeDetailsDto>.SuccessResponse(showTimeDetailsDto);
        }

        public async Task<ServiceResponse<ShowTimeDto>> CreateShowTimeAsync(CreateShowTimeDto createShowTimeDto)
        {
            // Validate movie exists
            var movie = await _unitOfWork.Movies.GetByIdAsync(createShowTimeDto.MovieId);
            if (movie == null)
            {
                return ServiceResponse<ShowTimeDto>.FailureResponse("Movie not found");
            }

            // Validate hall exists
            var hall = await _unitOfWork.Halls.GetHallWithSeatsAsync(createShowTimeDto.HallId);
            if (hall == null)
            {
                return ServiceResponse<ShowTimeDto>.FailureResponse("Hall not found");
            }

            // Calculate end time based on movie duration
            var endTime = createShowTimeDto.StartTime.AddMinutes(movie.DurationMinutes);

            var showTime = new ShowTime
            {
                MovieId = createShowTimeDto.MovieId,
                HallId = createShowTimeDto.HallId,
                StartTime = createShowTimeDto.StartTime,
                EndTime = endTime,
                BasePrice = createShowTimeDto.BasePrice,
                AvailableSeats = hall.TotalSeats
            };

            await _unitOfWork.ShowTimes.AddAsync(showTime);
            await _unitOfWork.SaveChangesAsync();

            // Create ShowTimeSeats for all seats in the hall
            var showTimeSeats = new List<ShowTimeSeat>();
            foreach (var seat in hall.Seats)
            {
                var price = seat.SeatType == "VIP" ? createShowTimeDto.BasePrice * 1.5m :
                           seat.SeatType == "Premium" ? createShowTimeDto.BasePrice * 1.3m :
                           createShowTimeDto.BasePrice;

                showTimeSeats.Add(new ShowTimeSeat
                {
                    ShowTimeId = showTime.Id,
                    SeatId = seat.Id,
                    Status = SeatStatus.Available,
                    Price = price
                });
            }

            await _unitOfWork.ShowTimeSeats.AddRangeAsync(showTimeSeats);
            await _unitOfWork.SaveChangesAsync();

            var showTimeDto = _mapper.Map<ShowTimeDto>(showTime);
            return ServiceResponse<ShowTimeDto>.SuccessResponse(showTimeDto, "ShowTime created successfully");
        }

        public async Task<ServiceResponse<ShowTimeDto>> UpdateShowTimeAsync(int id, UpdateShowTimeDto updateShowTimeDto)
        {
            var showTime = await _unitOfWork.ShowTimes.GetByIdAsync(id);
            if (showTime == null)
            {
                return ServiceResponse<ShowTimeDto>.FailureResponse("ShowTime not found");
            }

            if (updateShowTimeDto.MovieId.HasValue)
            {
                var movie = await _unitOfWork.Movies.GetByIdAsync(updateShowTimeDto.MovieId.Value);
                if (movie == null)
                {
                    return ServiceResponse<ShowTimeDto>.FailureResponse("Movie not found");
                }
                showTime.MovieId = updateShowTimeDto.MovieId.Value;
            }

            if (updateShowTimeDto.HallId.HasValue)
            {
                var hall = await _unitOfWork.Halls.GetByIdAsync(updateShowTimeDto.HallId.Value);
                if (hall == null)
                {
                    return ServiceResponse<ShowTimeDto>.FailureResponse("Hall not found");
                }
                showTime.HallId = updateShowTimeDto.HallId.Value;
            }

            if (updateShowTimeDto.StartTime.HasValue)
            {
                showTime.StartTime = updateShowTimeDto.StartTime.Value;
                var movie = await _unitOfWork.Movies.GetByIdAsync(showTime.MovieId);
                showTime.EndTime = updateShowTimeDto.StartTime.Value.AddMinutes(movie!.DurationMinutes);
            }

            if (updateShowTimeDto.BasePrice.HasValue)
                showTime.BasePrice = updateShowTimeDto.BasePrice.Value;

            await _unitOfWork.ShowTimes.UpdateAsync(showTime);
            await _unitOfWork.SaveChangesAsync();

            var showTimeDto = _mapper.Map<ShowTimeDto>(showTime);
            return ServiceResponse<ShowTimeDto>.SuccessResponse(showTimeDto, "ShowTime updated successfully");
        }

        public async Task<ServiceResponse<bool>> DeleteShowTimeAsync(int id)
        {
            var showTime = await _unitOfWork.ShowTimes.GetByIdAsync(id);
            if (showTime == null)
            {
                return ServiceResponse<bool>.FailureResponse("ShowTime not found");
            }

            // Check if there are any bookings
            var bookings = await _unitOfWork.Bookings.GetBookingsByShowTimeAsync(id);
            if (bookings.Any(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Pending))
            {
                return ServiceResponse<bool>.FailureResponse("Cannot delete showtime with active bookings");
            }

            showTime.IsDeleted = true;
            showTime.DeletedDate = DateTime.UtcNow;
            await _unitOfWork.ShowTimes.UpdateAsync(showTime);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse<bool>.SuccessResponse(true, "ShowTime deleted successfully");
        }

        public async Task<ServiceResponse<IEnumerable<SeatDto>>> GetAvailableSeatsAsync(int showTimeId)
        {
            var showTime = await _unitOfWork.ShowTimes.GetByIdAsync(showTimeId);
            if (showTime == null)
            {
                return ServiceResponse<IEnumerable<SeatDto>>.FailureResponse("ShowTime not found");
            }

            var seats = await _unitOfWork.ShowTimeSeats.GetAvailableSeatsByShowTimeAsync(showTimeId);
            var seatDtos = _mapper.Map<IEnumerable<SeatDto>>(seats);
            return ServiceResponse<IEnumerable<SeatDto>>.SuccessResponse(seatDtos);
        }
    }
}
