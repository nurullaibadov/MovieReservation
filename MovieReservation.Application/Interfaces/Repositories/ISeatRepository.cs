using MovieReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Repositories
{
    public interface ISeatRepository : IGenericRepository<Seat>
    {
        Task<IEnumerable<Seat>> GetSeatsByHallAsync(int hallId);
        Task<Seat?> GetSeatBySeatNumberAsync(int hallId, string seatNumber);
    }
}
