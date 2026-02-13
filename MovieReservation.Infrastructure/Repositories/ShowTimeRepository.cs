using Microsoft.EntityFrameworkCore;
using MovieReservation.Application.Interfaces.Repositories;
using MovieReservation.Domain.Entities;
using MovieReservation.Infrastructure.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Infrastructure.Repositories
{
    public class ShowTimeRepository : GenericRepository<ShowTime>, IShowTimeRepository
    {
        public ShowTimeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ShowTime>> GetShowTimesByMovieAsync(int movieId)
        {
            return await _dbSet
                .Include(st => st.Hall)
                    .ThenInclude(h => h.Theater)
                .Where(st => st.MovieId == movieId && st.StartTime > DateTime.UtcNow)
                .OrderBy(st => st.StartTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShowTime>> GetShowTimesByDateAsync(DateTime date)
        {
            var startOfDay = date.Date;
            var endOfDay = startOfDay.AddDays(1);

            return await _dbSet
                .Include(st => st.Movie)
                .Include(st => st.Hall)
                    .ThenInclude(h => h.Theater)
                .Where(st => st.StartTime >= startOfDay && st.StartTime < endOfDay)
                .OrderBy(st => st.StartTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShowTime>> GetShowTimesByMovieAndDateAsync(int movieId, DateTime date)
        {
            var startOfDay = date.Date;
            var endOfDay = startOfDay.AddDays(1);

            return await _dbSet
                .Include(st => st.Hall)
                    .ThenInclude(h => h.Theater)
                .Where(st => st.MovieId == movieId &&
                            st.StartTime >= startOfDay &&
                            st.StartTime < endOfDay)
                .OrderBy(st => st.StartTime)
                .ToListAsync();
        }

        public async Task<ShowTime?> GetShowTimeWithSeatsAsync(int showTimeId)
        {
            return await _dbSet
                .Include(st => st.Movie)
                .Include(st => st.Hall)
                    .ThenInclude(h => h.Theater)
                .Include(st => st.ShowTimeSeats)
                    .ThenInclude(sts => sts.Seat)
                .FirstOrDefaultAsync(st => st.Id == showTimeId);
        }

        public async Task<IEnumerable<ShowTime>> GetShowTimesByTheaterAsync(int theaterId)
        {
            return await _dbSet
                .Include(st => st.Movie)
                .Include(st => st.Hall)
                .Where(st => st.Hall.TheaterId == theaterId && st.StartTime > DateTime.UtcNow)
                .OrderBy(st => st.StartTime)
                .ToListAsync();
        }
    }
}
