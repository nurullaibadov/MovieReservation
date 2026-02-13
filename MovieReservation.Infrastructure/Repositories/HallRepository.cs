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
    public class HallRepository : GenericRepository<Hall>, IHallRepository
    {
        public HallRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Hall>> GetHallsByTheaterAsync(int theaterId)
        {
            return await _dbSet
                .Where(h => h.TheaterId == theaterId)
                .ToListAsync();
        }

        public async Task<Hall?> GetHallWithSeatsAsync(int hallId)
        {
            return await _dbSet
                .Include(h => h.Seats)
                .Include(h => h.Theater)
                .FirstOrDefaultAsync(h => h.Id == hallId);
        }
    }
}
