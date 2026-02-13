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
    public class TheaterRepository : GenericRepository<Theater>, ITheaterRepository
    {
        public TheaterRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Theater>> GetTheatersByCityAsync(string city)
        {
            return await _dbSet
                .Where(t => t.City.ToLower() == city.ToLower())
                .ToListAsync();
        }

        public async Task<Theater?> GetTheaterWithHallsAsync(int theaterId)
        {
            return await _dbSet
                .Include(t => t.Halls)
                    .ThenInclude(h => h.Seats)
                .FirstOrDefaultAsync(t => t.Id == theaterId);
        }

        public async Task<IEnumerable<Theater>> GetTheatersWithMovieAsync(int movieId)
        {
            return await _dbSet
                .Include(t => t.Halls)
                    .ThenInclude(h => h.ShowTimes)
                .Where(t => t.Halls.Any(h => h.ShowTimes.Any(st => st.MovieId == movieId)))
                .ToListAsync();
        }
    }
}
