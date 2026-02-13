using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Infrastructure.Data.Configurations
{
    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(m => m.Genre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(m => m.Director)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.Cast)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(m => m.Language)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(m => m.PosterUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(m => m.TrailerUrl)
                .HasMaxLength(500);

            builder.Property(m => m.Country)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(m => m.Rating)
                .HasColumnType("decimal(3,1)");

            builder.HasQueryFilter(m => !m.IsDeleted);

            builder.HasIndex(m => m.Title);
            builder.HasIndex(m => m.Genre);
            builder.HasIndex(m => m.Status);
        }
    }
}
