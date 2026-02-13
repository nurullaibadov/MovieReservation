using Microsoft.EntityFrameworkCore.Storage;
using MovieReservation.Application.Interfaces.Repositories;
using MovieReservation.Infrastructure.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;

        public UnitOfWork(
            ApplicationDbContext context,
            IMovieRepository movies,
            ITheaterRepository theaters,
            IHallRepository halls,
            ISeatRepository seats,
            IShowTimeRepository showTimes,
            IShowTimeSeatRepository showTimeSeats,
            IBookingRepository bookings,
            IBookingSeatRepository bookingSeats,
            IPaymentRepository payments)
        {
            _context = context;
            Movies = movies;
            Theaters = theaters;
            Halls = halls;
            Seats = seats;
            ShowTimes = showTimes;
            ShowTimeSeats = showTimeSeats;
            Bookings = bookings;
            BookingSeats = bookingSeats;
            Payments = payments;
        }

        public IMovieRepository Movies { get; }
        public ITheaterRepository Theaters { get; }
        public IHallRepository Halls { get; }
        public ISeatRepository Seats { get; }
        public IShowTimeRepository ShowTimes { get; }
        public IShowTimeSeatRepository ShowTimeSeats { get; }
        public IBookingRepository Bookings { get; }
        public IBookingSeatRepository BookingSeats { get; }
        public IPaymentRepository Payments { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                }
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
