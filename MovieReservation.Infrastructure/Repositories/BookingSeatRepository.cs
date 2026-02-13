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
    public class BookingSeatRepository : GenericRepository<BookingSeat>, IBookingSeatRepository
    {
        public BookingSeatRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<BookingSeat>> GetSeatsByBookingAsync(int bookingId)
        {
            return await _dbSet
                .Include(bs => bs.ShowTimeSeat)
                    .ThenInclude(sts => sts.Seat)
                .Where(bs => bs.BookingId == bookingId)
                .ToListAsync();
        }
    }
}
