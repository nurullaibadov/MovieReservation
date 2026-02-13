using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;
using MovieReservation.Infrastructure.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Infrastructure.Data
{
    public static class SeedData
    {
        public static async Task SeedAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            // Seed Admin User
            if (!await userManager.Users.AnyAsync())
            {
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@moviereservation.com",
                    Email = "admin@moviereservation.com",
                    FirstName = "Admin",
                    LastName = "User",
                    PhoneNumber = "+994501234567",
                    EmailConfirmed = true,
                    IsActive = true
                };

                await userManager.CreateAsync(adminUser, "Admin@123");
                await userManager.AddToRoleAsync(adminUser, "Admin");

                var regularUser = new ApplicationUser
                {
                    UserName = "user@moviereservation.com",
                    Email = "user@moviereservation.com",
                    FirstName = "John",
                    LastName = "Doe",
                    PhoneNumber = "+994501234568",
                    EmailConfirmed = true,
                    IsActive = true
                };

                await userManager.CreateAsync(regularUser, "User@123");
                await userManager.AddToRoleAsync(regularUser, "User");
            }

            // Seed Movies
            if (!await context.Movies.AnyAsync())
            {
                var movies = new List<Movie>
                {
                    new Movie
                    {
                        Title = "The Shawshank Redemption",
                        Description = "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.",
                        DurationMinutes = 142,
                        Genre = "Drama",
                        Director = "Frank Darabont",
                        Cast = "Tim Robbins, Morgan Freeman",
                        Language = "English",
                        ReleaseDate = new DateTime(1994, 9, 23),
                        PosterUrl = "https://image.tmdb.org/t/p/w500/q6y0Go1tsGEsmtFryDOJo3dEmqu.jpg",
                        TrailerUrl = "https://www.youtube.com/watch?v=6hB3S9bIaco",
                        Rating = 9.3m,
                        Status = MovieStatus.NowShowing,
                        Country = "USA",
                        AgeRating = 15
                    },
                    new Movie
                    {
                        Title = "The Godfather",
                        Description = "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant son.",
                        DurationMinutes = 175,
                        Genre = "Crime, Drama",
                        Director = "Francis Ford Coppola",
                        Cast = "Marlon Brando, Al Pacino",
                        Language = "English",
                        ReleaseDate = new DateTime(1972, 3, 24),
                        PosterUrl = "https://image.tmdb.org/t/p/w500/3bhkrj58Vtu7enYsRolD1fZdja1.jpg",
                        TrailerUrl = "https://www.youtube.com/watch?v=sY1S34973zA",
                        Rating = 9.2m,
                        Status = MovieStatus.NowShowing,
                        Country = "USA",
                        AgeRating = 18
                    },
                    new Movie
                    {
                        Title = "Inception",
                        Description = "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea.",
                        DurationMinutes = 148,
                        Genre = "Action, Sci-Fi, Thriller",
                        Director = "Christopher Nolan",
                        Cast = "Leonardo DiCaprio, Joseph Gordon-Levitt",
                        Language = "English",
                        ReleaseDate = new DateTime(2010, 7, 16),
                        PosterUrl = "https://image.tmdb.org/t/p/w500/9gk7adHYeDvHkCSEqAvQNLV5Uge.jpg",
                        TrailerUrl = "https://www.youtube.com/watch?v=YoHD9XEInc0",
                        Rating = 8.8m,
                        Status = MovieStatus.NowShowing,
                        Country = "USA, UK",
                        AgeRating = 13
                    },
                    new Movie
                    {
                        Title = "Avatar 3",
                        Description = "The continuation of the epic saga on Pandora.",
                        DurationMinutes = 180,
                        Genre = "Action, Adventure, Fantasy",
                        Director = "James Cameron",
                        Cast = "Sam Worthington, Zoe Saldana",
                        Language = "English",
                        ReleaseDate = new DateTime(2025, 12, 20),
                        PosterUrl = "https://image.tmdb.org/t/p/w500/avatar3.jpg",
                        TrailerUrl = "https://www.youtube.com/watch?v=avatar3",
                        Rating = 0m,
                        Status = MovieStatus.ComingSoon,
                        Country = "USA",
                        AgeRating = 13
                    }
                };

                await context.Movies.AddRangeAsync(movies);
                await context.SaveChangesAsync();
            }

            // Seed Theaters
            if (!await context.Theaters.AnyAsync())
            {
                var theaters = new List<Theater>
                {
                    new Theater
                    {
                        Name = "CinemaPlus 28 Mall",
                        Address = "Neftchilar Avenue 37",
                        City = "Baku",
                        State = "Baku",
                        ZipCode = "AZ1000",
                        Phone = "+994125555555",
                        Email = "28mall@cinemaplus.az",
                        Latitude = 40.3755m,
                        Longitude = 49.8428m
                    },
                    new Theater
                    {
                        Name = "Park Cinema Ganjlik Mall",
                        Address = "Samad Vurgun 203",
                        City = "Baku",
                        State = "Baku",
                        ZipCode = "AZ1000",
                        Phone = "+994125666666",
                        Email = "ganjlik@parkcinema.az",
                        Latitude = 40.3947m,
                        Longitude = 49.8432m
                    }
                };

                await context.Theaters.AddRangeAsync(theaters);
                await context.SaveChangesAsync();

                // Seed Halls for each theater
                var theater1 = theaters[0];
                var halls = new List<Hall>
                {
                    new Hall { Name = "Hall 1", TheaterId = theater1.Id, TotalSeats = 100, Rows = 10, SeatsPerRow = 10 },
                    new Hall { Name = "Hall 2", TheaterId = theater1.Id, TotalSeats = 80, Rows = 8, SeatsPerRow = 10 },
                    new Hall { Name = "VIP Hall", TheaterId = theater1.Id, TotalSeats = 50, Rows = 5, SeatsPerRow = 10 }
                };

                await context.Halls.AddRangeAsync(halls);
                await context.SaveChangesAsync();

                // Seed Seats for each hall
                foreach (var hall in halls)
                {
                    var seats = new List<Seat>();
                    for (int row = 1; row <= hall.Rows; row++)
                    {
                        for (int col = 1; col <= hall.SeatsPerRow; col++)
                        {
                            var seatType = hall.Name == "VIP Hall" ? "VIP" :
                                         row <= 2 ? "Premium" : "Regular";

                            seats.Add(new Seat
                            {
                                HallId = hall.Id,
                                SeatNumber = $"{(char)(64 + row)}{col}",
                                RowName = $"{(char)(64 + row)}",
                                ColumnNumber = col,
                                SeatType = seatType
                            });
                        }
                    }
                    await context.Seats.AddRangeAsync(seats);
                }
                await context.SaveChangesAsync();
            }
        }
    }
}
