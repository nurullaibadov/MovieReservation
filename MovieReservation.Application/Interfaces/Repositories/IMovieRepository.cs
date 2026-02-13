using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Repositories
{
    public interface IMovieRepository : IGenericRepository<Movie>
    {
        Task<IEnumerable<Movie>> GetMoviesByStatusAsync(MovieStatus status);
        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(string genre);
        Task<IEnumerable<Movie>> SearchMoviesAsync(string searchTerm);
        Task<IEnumerable<Movie>> GetNowShowingMoviesAsync();
        Task<IEnumerable<Movie>> GetComingSoonMoviesAsync();
        Task<Movie?> GetMovieWithShowTimesAsync(int movieId);
    }
}
