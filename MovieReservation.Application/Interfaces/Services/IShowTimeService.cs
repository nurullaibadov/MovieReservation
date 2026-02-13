using MovieReservation.Application.DTOs.Common;
using MovieReservation.Application.DTOs.ShowTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Services
{
    public interface IShowTimeService
    {
        Task<ServiceResponse<ShowTimeDto>> GetShowTimeByIdAsync(int id);
        Task<ServiceResponse<IEnumerable<ShowTimeDto>>> GetShowTimesByMovieAsync(int movieId);
        Task<ServiceResponse<IEnumerable<ShowTimeDto>>> GetShowTimesByDateAsync(DateTime date);
        Task<ServiceResponse<IEnumerable<ShowTimeDto>>> GetShowTimesByMovieAndDateAsync(int movieId, DateTime date);
        Task<ServiceResponse<ShowTimeDetailsDto>> GetShowTimeDetailsAsync(int id);
        Task<ServiceResponse<ShowTimeDto>> CreateShowTimeAsync(CreateShowTimeDto createShowTimeDto);
        Task<ServiceResponse<ShowTimeDto>> UpdateShowTimeAsync(int id, UpdateShowTimeDto updateShowTimeDto);
        Task<ServiceResponse<bool>> DeleteShowTimeAsync(int id);
        Task<ServiceResponse<IEnumerable<SeatDto>>> GetAvailableSeatsAsync(int showTimeId);
    }
}
