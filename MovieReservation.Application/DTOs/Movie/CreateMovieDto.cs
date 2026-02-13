using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.DTOs.Movie
{
    public class CreateMovieDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Duration is required")]
        [Range(1, 500, ErrorMessage = "Duration must be between 1 and 500 minutes")]
        public int DurationMinutes { get; set; }

        [Required(ErrorMessage = "Genre is required")]
        [StringLength(100, ErrorMessage = "Genre cannot exceed 100 characters")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Director is required")]
        [StringLength(200, ErrorMessage = "Director cannot exceed 200 characters")]
        public string Director { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cast is required")]
        [StringLength(500, ErrorMessage = "Cast cannot exceed 500 characters")]
        public string Cast { get; set; } = string.Empty;

        [Required(ErrorMessage = "Language is required")]
        [StringLength(50, ErrorMessage = "Language cannot exceed 50 characters")]
        public string Language { get; set; } = string.Empty;

        [Required(ErrorMessage = "Release date is required")]
        public DateTime ReleaseDate { get; set; }

        [Required(ErrorMessage = "Poster URL is required")]
        [Url(ErrorMessage = "Invalid URL format")]
        public string PosterUrl { get; set; } = string.Empty;

        [Url(ErrorMessage = "Invalid URL format")]
        public string TrailerUrl { get; set; } = string.Empty;

        [Range(0, 10, ErrorMessage = "Rating must be between 0 and 10")]
        public decimal Rating { get; set; }

        [Required(ErrorMessage = "Status is required")]
        public MovieStatus Status { get; set; }

        [Required(ErrorMessage = "Country is required")]
        [StringLength(100, ErrorMessage = "Country cannot exceed 100 characters")]
        public string Country { get; set; } = string.Empty;

        [Range(0, 21, ErrorMessage = "Age rating must be between 0 and 21")]
        public int AgeRating { get; set; }
    }
}
