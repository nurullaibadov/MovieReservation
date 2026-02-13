using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Repositories
{
    public interface IShowTimeSeatRepository : IGenericRepository<ShowTimeSeat>
    {
        Task<IEnumerable<ShowTimeSeat>> GetSeatsByShowTimeAsync(int showTimeId);
        Task<IEnumerable<ShowTimeSeat>> GetAvailableSeatsByShowTimeAsync(int showTimeId);
        Task<ShowTimeSeat?> GetShowTimeSeatAsync(int showTimeId, int seatId);
        Task UpdateSeatStatusAsync(int showTimeSeatId, SeatStatus status);
        Task<int> GetAvailableSeatsCountAsync(int showTimeId);
    }
}
