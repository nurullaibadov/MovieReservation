using MovieReservation.Application.DTOs.Common;
using MovieReservation.Application.DTOs.Theater;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Services
{
    public interface ITheaterService
    {
        Task<ServiceResponse<TheaterDto>> GetTheaterByIdAsync(int id);
        Task<ServiceResponse<IEnumerable<TheaterDto>>> GetAllTheatersAsync();
        Task<ServiceResponse<IEnumerable<TheaterDto>>> GetTheatersByCityAsync(string city);
        Task<ServiceResponse<TheaterDetailsDto>> GetTheaterDetailsAsync(int id);
        Task<ServiceResponse<TheaterDto>> CreateTheaterAsync(CreateTheaterDto createTheaterDto);
        Task<ServiceResponse<TheaterDto>> UpdateTheaterAsync(int id, UpdateTheaterDto updateTheaterDto);
        Task<ServiceResponse<bool>> DeleteTheaterAsync(int id);
    }
}
