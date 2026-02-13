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
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        public BookingRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Booking>> GetBookingsByUserAsync(string userId)
        {
            return await _dbSet
                .Include(b => b.ShowTime)
                    .ThenInclude(st => st.Movie)
                .Include(b => b.ShowTime)
                    .ThenInclude(st => st.Hall)
                        .ThenInclude(h => h.Theater)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<Booking?> GetBookingByNumberAsync(string bookingNumber)
        {
            return await _dbSet
                .Include(b => b.ShowTime)
                    .ThenInclude(st => st.Movie)
                .Include(b => b.ShowTime)
                    .ThenInclude(st => st.Hall)
                        .ThenInclude(h => h.Theater)
                .Include(b => b.BookingSeats)
                    .ThenInclude(bs => bs.ShowTimeSeat)
                        .ThenInclude(sts => sts.Seat)
                .FirstOrDefaultAsync(b => b.BookingNumber == bookingNumber);
        }

        public async Task<Booking?> GetBookingWithDetailsAsync(int bookingId)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.ShowTime)
                    .ThenInclude(st => st.Movie)
                .Include(b => b.ShowTime)
                    .ThenInclude(st => st.Hall)
                        .ThenInclude(h => h.Theater)
                .Include(b => b.BookingSeats)
                    .ThenInclude(bs => bs.ShowTimeSeat)
                        .ThenInclude(sts => sts.Seat)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.Id == bookingId);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByStatusAsync(BookingStatus status)
        {
            return await _dbSet
                .Include(b => b.ShowTime)
                    .ThenInclude(st => st.Movie)
                .Where(b => b.Status == status)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsByShowTimeAsync(int showTimeId)
        {
            return await _dbSet
                .Include(b => b.User)
                .Include(b => b.BookingSeats)
                    .ThenInclude(bs => bs.ShowTimeSeat)
                        .ThenInclude(sts => sts.Seat)
                .Where(b => b.ShowTimeId == showTimeId)
                .ToListAsync();
        }

        public async Task<string> GenerateBookingNumberAsync()
        {
            var random = new Random();
            string bookingNumber;
            bool exists;

            do
            {
                bookingNumber = $"BK{DateTime.UtcNow:yyyyMMdd}{random.Next(1000, 9999)}";
                exists = await _dbSet.AnyAsync(b => b.BookingNumber == bookingNumber);
            } while (exists);

            return bookingNumber;
        }
    }
}
