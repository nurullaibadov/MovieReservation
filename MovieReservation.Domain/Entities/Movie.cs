using MovieReservation.Domain.Common;
using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Domain.Entities
{
    public class Movie : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public string Cast { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public string PosterUrl { get; set; } = string.Empty;
        public string TrailerUrl { get; set; } = string.Empty;
        public decimal Rating { get; set; }
        public MovieStatus Status { get; set; }
        public string Country { get; set; } = string.Empty;
        public int AgeRating { get; set; }

        // Navigation Properties
        public virtual ICollection<ShowTime> ShowTimes { get; set; } = new List<ShowTime>();
    }
}
