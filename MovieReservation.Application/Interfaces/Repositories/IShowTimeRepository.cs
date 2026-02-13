using MovieReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Repositories
{
    public interface IShowTimeRepository : IGenericRepository<ShowTime>
    {
        Task<IEnumerable<ShowTime>> GetShowTimesByMovieAsync(int movieId);
        Task<IEnumerable<ShowTime>> GetShowTimesByDateAsync(DateTime date);
        Task<IEnumerable<ShowTime>> GetShowTimesByMovieAndDateAsync(int movieId, DateTime date);
        Task<ShowTime?> GetShowTimeWithSeatsAsync(int showTimeId);
        Task<IEnumerable<ShowTime>> GetShowTimesByTheaterAsync(int theaterId);
    }
}
