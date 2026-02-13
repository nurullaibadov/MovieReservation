using AutoMapper;
using MovieReservation.Application.DTOs.Common;
using MovieReservation.Application.DTOs.Movie;
using MovieReservation.Application.Interfaces.Repositories;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Services
{
    public class MovieService : IMovieService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MovieService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ServiceResponse<MovieDto>> GetMovieByIdAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(id);
            if (movie == null)
            {
                return ServiceResponse<MovieDto>.FailureResponse("Movie not found");
            }

            var movieDto = _mapper.Map<MovieDto>(movie);
            return ServiceResponse<MovieDto>.SuccessResponse(movieDto);
        }

        public async Task<ServiceResponse<IEnumerable<MovieDto>>> GetAllMoviesAsync()
        {
            var movies = await _unitOfWork.Movies.GetAllAsync();
            var movieDtos = _mapper.Map<IEnumerable<MovieDto>>(movies);
            return ServiceResponse<IEnumerable<MovieDto>>.SuccessResponse(movieDtos);
        }

        public async Task<ServiceResponse<PagedResult<MovieDto>>> GetPagedMoviesAsync(int pageNumber, int pageSize)
        {
            var movies = await _unitOfWork.Movies.GetPagedAsync(pageNumber, pageSize);
            var totalCount = await _unitOfWork.Movies.CountAsync();

            var movieDtos = _mapper.Map<IEnumerable<MovieDto>>(movies);

            var pagedResult = new PagedResult<MovieDto>
            {
                Items = movieDtos,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            return ServiceResponse<PagedResult<MovieDto>>.SuccessResponse(pagedResult);
        }

        public async Task<ServiceResponse<IEnumerable<MovieDto>>> GetNowShowingMoviesAsync()
        {
            var movies = await _unitOfWork.Movies.GetNowShowingMoviesAsync();
            var movieDtos = _mapper.Map<IEnumerable<MovieDto>>(movies);
            return ServiceResponse<IEnumerable<MovieDto>>.SuccessResponse(movieDtos);
        }

        public async Task<ServiceResponse<IEnumerable<MovieDto>>> GetComingSoonMoviesAsync()
        {
            var movies = await _unitOfWork.Movies.GetComingSoonMoviesAsync();
            var movieDtos = _mapper.Map<IEnumerable<MovieDto>>(movies);
            return ServiceResponse<IEnumerable<MovieDto>>.SuccessResponse(movieDtos);
        }

        public async Task<ServiceResponse<IEnumerable<MovieDto>>> SearchMoviesAsync(string searchTerm)
        {
            var movies = await _unitOfWork.Movies.SearchMoviesAsync(searchTerm);
            var movieDtos = _mapper.Map<IEnumerable<MovieDto>>(movies);
            return ServiceResponse<IEnumerable<MovieDto>>.SuccessResponse(movieDtos);
        }

        public async Task<ServiceResponse<IEnumerable<MovieDto>>> GetMoviesByGenreAsync(string genre)
        {
            var movies = await _unitOfWork.Movies.GetMoviesByGenreAsync(genre);
            var movieDtos = _mapper.Map<IEnumerable<MovieDto>>(movies);
            return ServiceResponse<IEnumerable<MovieDto>>.SuccessResponse(movieDtos);
        }

        public async Task<ServiceResponse<MovieDetailsDto>> GetMovieDetailsAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetMovieWithShowTimesAsync(id);
            if (movie == null)
            {
                return ServiceResponse<MovieDetailsDto>.FailureResponse("Movie not found");
            }

            var movieDetailsDto = _mapper.Map<MovieDetailsDto>(movie);
            return ServiceResponse<MovieDetailsDto>.SuccessResponse(movieDetailsDto);
        }

        public async Task<ServiceResponse<MovieDto>> CreateMovieAsync(CreateMovieDto createMovieDto)
        {
            var movie = _mapper.Map<Movie>(createMovieDto);
            await _unitOfWork.Movies.AddAsync(movie);
            await _unitOfWork.SaveChangesAsync();

            var movieDto = _mapper.Map<MovieDto>(movie);
            return ServiceResponse<MovieDto>.SuccessResponse(movieDto, "Movie created successfully");
        }

        public async Task<ServiceResponse<MovieDto>> UpdateMovieAsync(int id, UpdateMovieDto updateMovieDto)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(id);
            if (movie == null)
            {
                return ServiceResponse<MovieDto>.FailureResponse("Movie not found");
            }

            // Update only non-null properties
            if (!string.IsNullOrEmpty(updateMovieDto.Title))
                movie.Title = updateMovieDto.Title;
            if (!string.IsNullOrEmpty(updateMovieDto.Description))
                movie.Description = updateMovieDto.Description;
            if (updateMovieDto.DurationMinutes.HasValue)
                movie.DurationMinutes = updateMovieDto.DurationMinutes.Value;
            if (!string.IsNullOrEmpty(updateMovieDto.Genre))
                movie.Genre = updateMovieDto.Genre;
            if (!string.IsNullOrEmpty(updateMovieDto.Director))
                movie.Director = updateMovieDto.Director;
            if (!string.IsNullOrEmpty(updateMovieDto.Cast))
                movie.Cast = updateMovieDto.Cast;
            if (!string.IsNullOrEmpty(updateMovieDto.Language))
                movie.Language = updateMovieDto.Language;
            if (updateMovieDto.ReleaseDate.HasValue)
                movie.ReleaseDate = updateMovieDto.ReleaseDate.Value;
            if (!string.IsNullOrEmpty(updateMovieDto.PosterUrl))
                movie.PosterUrl = updateMovieDto.PosterUrl;
            if (!string.IsNullOrEmpty(updateMovieDto.TrailerUrl))
                movie.TrailerUrl = updateMovieDto.TrailerUrl;
            if (updateMovieDto.Rating.HasValue)
                movie.Rating = updateMovieDto.Rating.Value;
            if (updateMovieDto.Status.HasValue)
                movie.Status = updateMovieDto.Status.Value;
            if (!string.IsNullOrEmpty(updateMovieDto.Country))
                movie.Country = updateMovieDto.Country;
            if (updateMovieDto.AgeRating.HasValue)
                movie.AgeRating = updateMovieDto.AgeRating.Value;

            await _unitOfWork.Movies.UpdateAsync(movie);
            await _unitOfWork.SaveChangesAsync();

            var movieDto = _mapper.Map<MovieDto>(movie);
            return ServiceResponse<MovieDto>.SuccessResponse(movieDto, "Movie updated successfully");
        }

        public async Task<ServiceResponse<bool>> DeleteMovieAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(id);
            if (movie == null)
            {
                return ServiceResponse<bool>.FailureResponse("Movie not found");
            }

            movie.IsDeleted = true;
            movie.DeletedDate = DateTime.UtcNow;
            await _unitOfWork.Movies.UpdateAsync(movie);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse<bool>.SuccessResponse(true, "Movie deleted successfully");
        }
    }
}
