using MovieReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Repositories
{
    public interface IHallRepository : IGenericRepository<Hall>
    {
        Task<IEnumerable<Hall>> GetHallsByTheaterAsync(int theaterId);
        Task<Hall?> GetHallWithSeatsAsync(int hallId);
    }
}
