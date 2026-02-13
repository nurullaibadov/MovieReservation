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
    public class ShowTimeSeatRepository : GenericRepository<ShowTimeSeat>, IShowTimeSeatRepository
    {
        public ShowTimeSeatRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ShowTimeSeat>> GetSeatsByShowTimeAsync(int showTimeId)
        {
            return await _dbSet
                .Include(sts => sts.Seat)
                .Where(sts => sts.ShowTimeId == showTimeId)
                .OrderBy(sts => sts.Seat.RowName)
                .ThenBy(sts => sts.Seat.ColumnNumber)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShowTimeSeat>> GetAvailableSeatsByShowTimeAsync(int showTimeId)
        {
            return await _dbSet
                .Include(sts => sts.Seat)
                .Where(sts => sts.ShowTimeId == showTimeId && sts.Status == SeatStatus.Available)
                .OrderBy(sts => sts.Seat.RowName)
                .ThenBy(sts => sts.Seat.ColumnNumber)
                .ToListAsync();
        }

        public async Task<ShowTimeSeat?> GetShowTimeSeatAsync(int showTimeId, int seatId)
        {
            return await _dbSet
                .Include(sts => sts.Seat)
                .FirstOrDefaultAsync(sts => sts.ShowTimeId == showTimeId && sts.SeatId == seatId);
        }

        public async Task UpdateSeatStatusAsync(int showTimeSeatId, SeatStatus status)
        {
            var showTimeSeat = await _dbSet.FindAsync(showTimeSeatId);
            if (showTimeSeat != null)
            {
                showTimeSeat.Status = status;
                _dbSet.Update(showTimeSeat);
            }
        }

        public async Task<int> GetAvailableSeatsCountAsync(int showTimeId)
        {
            return await _dbSet
                .CountAsync(sts => sts.ShowTimeId == showTimeId && sts.Status == SeatStatus.Available);
        }
    }
}
