using Microsoft.EntityFrameworkCore;
using MovieReservation.Application.Interfaces.Repositories;
using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;
using MovieReservation.Infrastructure.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Infrastructure.Repositories
{
    public class MovieRepository : GenericRepository<Movie>, IMovieRepository
    {
        public MovieRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Movie>> GetMoviesByStatusAsync(MovieStatus status)
        {
            return await _dbSet
                .Where(m => m.Status == status)
                .OrderByDescending(m => m.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(string genre)
        {
            return await _dbSet
                .Where(m => m.Genre.Contains(genre))
                .OrderByDescending(m => m.Rating)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> SearchMoviesAsync(string searchTerm)
        {
            return await _dbSet
                .Where(m => m.Title.Contains(searchTerm) ||
                           m.Description.Contains(searchTerm) ||
                           m.Cast.Contains(searchTerm) ||
                           m.Director.Contains(searchTerm))
                .OrderByDescending(m => m.Rating)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetNowShowingMoviesAsync()
        {
            return await _dbSet
                .Where(m => m.Status == MovieStatus.NowShowing)
                .OrderByDescending(m => m.Rating)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetComingSoonMoviesAsync()
        {
            return await _dbSet
                .Where(m => m.Status == MovieStatus.ComingSoon)
                .OrderBy(m => m.ReleaseDate)
                .ToListAsync();
        }

        public async Task<Movie?> GetMovieWithShowTimesAsync(int movieId)
        {
            return await _dbSet
                .Include(m => m.ShowTimes)
                    .ThenInclude(st => st.Hall)
                        .ThenInclude(h => h.Theater)
                .FirstOrDefaultAsync(m => m.Id == movieId);
        }
    }
}
