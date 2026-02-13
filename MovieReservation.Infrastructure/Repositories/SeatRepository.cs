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
    public class SeatRepository : GenericRepository<Seat>, ISeatRepository
    {
        public SeatRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Seat>> GetSeatsByHallAsync(int hallId)
        {
            return await _dbSet
                .Where(s => s.HallId == hallId)
                .OrderBy(s => s.RowName)
                .ThenBy(s => s.ColumnNumber)
                .ToListAsync();
        }

        public async Task<Seat?> GetSeatBySeatNumberAsync(int hallId, string seatNumber)
        {
            return await _dbSet
                .FirstOrDefaultAsync(s => s.HallId == hallId && s.SeatNumber == seatNumber);
        }
    }
}
