using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IMovieRepository Movies { get; }
        ITheaterRepository Theaters { get; }
        IHallRepository Halls { get; }
        ISeatRepository Seats { get; }
        IShowTimeRepository ShowTimes { get; }
        IShowTimeSeatRepository ShowTimeSeats { get; }
        IBookingRepository Bookings { get; }
        IBookingSeatRepository BookingSeats { get; }
        IPaymentRepository Payments { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
