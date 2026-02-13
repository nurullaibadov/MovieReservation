using MovieReservation.Application.DTOs.Common;
using MovieReservation.Application.DTOs.Movie;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Services
{
    public interface IMovieService
    {
        Task<ServiceResponse<MovieDto>> GetMovieByIdAsync(int id);
        Task<ServiceResponse<IEnumerable<MovieDto>>> GetAllMoviesAsync();
        Task<ServiceResponse<PagedResult<MovieDto>>> GetPagedMoviesAsync(int pageNumber, int pageSize);
        Task<ServiceResponse<IEnumerable<MovieDto>>> GetNowShowingMoviesAsync();
        Task<ServiceResponse<IEnumerable<MovieDto>>> GetComingSoonMoviesAsync();
        Task<ServiceResponse<IEnumerable<MovieDto>>> SearchMoviesAsync(string searchTerm);
        Task<ServiceResponse<IEnumerable<MovieDto>>> GetMoviesByGenreAsync(string genre);
        Task<ServiceResponse<MovieDetailsDto>> GetMovieDetailsAsync(int id);
        Task<ServiceResponse<MovieDto>> CreateMovieAsync(CreateMovieDto createMovieDto);
        Task<ServiceResponse<MovieDto>> UpdateMovieAsync(int id, UpdateMovieDto updateMovieDto);
        Task<ServiceResponse<bool>> DeleteMovieAsync(int id);
    }
}
