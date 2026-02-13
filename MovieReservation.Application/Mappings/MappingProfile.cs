using AutoMapper;
using MovieReservation.Application.DTOs.Booking;
using MovieReservation.Application.DTOs.Movie;
using MovieReservation.Application.DTOs.Payment;
using MovieReservation.Application.DTOs.ShowTime;
using MovieReservation.Application.DTOs.Theater;
using MovieReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Movie Mappings
            CreateMap<Movie, MovieDto>();
            CreateMap<CreateMovieDto, Movie>();
            CreateMap<UpdateMovieDto, Movie>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Movie, MovieDetailsDto>()
                .ForMember(dest => dest.ShowTimes, opt => opt.MapFrom(src => src.ShowTimes));

            // Theater Mappings
            CreateMap<Theater, TheaterDto>();
            CreateMap<CreateTheaterDto, Theater>();
            CreateMap<UpdateTheaterDto, Theater>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Theater, TheaterDetailsDto>()
                .ForMember(dest => dest.Halls, opt => opt.MapFrom(src => src.Halls));

            CreateMap<Hall, HallDto>();

            // ShowTime Mappings
            CreateMap<ShowTime, ShowTimeDto>()
                .ForMember(dest => dest.MovieTitle, opt => opt.MapFrom(src => src.Movie.Title))
                .ForMember(dest => dest.HallName, opt => opt.MapFrom(src => src.Hall.Name))
                .ForMember(dest => dest.TheaterName, opt => opt.MapFrom(src => src.Hall.Theater.Name));

            CreateMap<CreateShowTimeDto, ShowTime>();
            CreateMap<UpdateShowTimeDto, ShowTime>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<ShowTime, ShowTimeDetailsDto>()
                .ForMember(dest => dest.MovieTitle, opt => opt.MapFrom(src => src.Movie.Title))
                .ForMember(dest => dest.MoviePosterUrl, opt => opt.MapFrom(src => src.Movie.PosterUrl))
                .ForMember(dest => dest.HallName, opt => opt.MapFrom(src => src.Hall.Name))
                .ForMember(dest => dest.TheaterName, opt => opt.MapFrom(src => src.Hall.Theater.Name))
                .ForMember(dest => dest.TheaterAddress, opt => opt.MapFrom(src => src.Hall.Theater.Address))
                .ForMember(dest => dest.TotalSeats, opt => opt.MapFrom(src => src.Hall.TotalSeats))
                .ForMember(dest => dest.Seats, opt => opt.MapFrom(src => src.ShowTimeSeats));

            CreateMap<ShowTimeSeat, SeatDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Seat.Id))
                .ForMember(dest => dest.ShowTimeSeatId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.SeatNumber, opt => opt.MapFrom(src => src.Seat.SeatNumber))
                .ForMember(dest => dest.RowName, opt => opt.MapFrom(src => src.Seat.RowName))
                .ForMember(dest => dest.ColumnNumber, opt => opt.MapFrom(src => src.Seat.ColumnNumber))
                .ForMember(dest => dest.SeatType, opt => opt.MapFrom(src => src.Seat.SeatType));

            // Booking Mappings
            CreateMap<Booking, BookingDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => $"{src.User.FirstName} {src.User.LastName}"))
                .ForMember(dest => dest.MovieTitle, opt => opt.MapFrom(src => src.ShowTime.Movie.Title))
                .ForMember(dest => dest.TheaterName, opt => opt.MapFrom(src => src.ShowTime.Hall.Theater.Name))
                .ForMember(dest => dest.ShowTime, opt => opt.MapFrom(src => src.ShowTime.StartTime));

            CreateMap<Booking, BookingDetailsDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => $"{src.User.FirstName} {src.User.LastName}"))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.MovieTitle, opt => opt.MapFrom(src => src.ShowTime.Movie.Title))
                .ForMember(dest => dest.MoviePosterUrl, opt => opt.MapFrom(src => src.ShowTime.Movie.PosterUrl))
                .ForMember(dest => dest.TheaterName, opt => opt.MapFrom(src => src.ShowTime.Hall.Theater.Name))
                .ForMember(dest => dest.TheaterAddress, opt => opt.MapFrom(src => src.ShowTime.Hall.Theater.Address))
                .ForMember(dest => dest.HallName, opt => opt.MapFrom(src => src.ShowTime.Hall.Name))
                .ForMember(dest => dest.ShowTime, opt => opt.MapFrom(src => src.ShowTime.StartTime))
                .ForMember(dest => dest.Seats, opt => opt.MapFrom(src => src.BookingSeats));

            CreateMap<BookingSeat, BookingSeatDto>()
                .ForMember(dest => dest.SeatNumber, opt => opt.MapFrom(src => src.ShowTimeSeat.Seat.SeatNumber))
                .ForMember(dest => dest.RowName, opt => opt.MapFrom(src => src.ShowTimeSeat.Seat.RowName))
                .ForMember(dest => dest.ColumnNumber, opt => opt.MapFrom(src => src.ShowTimeSeat.Seat.ColumnNumber));

            // Payment Mappings
            CreateMap<Payment, PaymentDto>()
                .ForMember(dest => dest.BookingNumber, opt => opt.MapFrom(src => src.Booking.BookingNumber));
        }
    }
}
