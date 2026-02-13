using MovieReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Repositories
{
    public interface ITheaterRepository : IGenericRepository<Theater>
    {
        Task<IEnumerable<Theater>> GetTheatersByCityAsync(string city);
        Task<Theater?> GetTheaterWithHallsAsync(int theaterId);
        Task<IEnumerable<Theater>> GetTheatersWithMovieAsync(int movieId);
    }
}
