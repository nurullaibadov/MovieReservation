using MovieReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Repositories
{
    public interface IBookingSeatRepository : IGenericRepository<BookingSeat>
    {
        Task<IEnumerable<BookingSeat>> GetSeatsByBookingAsync(int bookingId);
    }
}
