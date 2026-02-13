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
    public class BookingSeatConfiguration : IEntityTypeConfiguration<BookingSeat>
    {
        public void Configure(EntityTypeBuilder<BookingSeat> builder)
        {
            builder.HasKey(bs => bs.Id);

            builder.Property(bs => bs.Price)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(bs => bs.Booking)
                .WithMany(b => b.BookingSeats)
                .HasForeignKey(bs => bs.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(bs => bs.ShowTimeSeat)
                .WithMany(sts => sts.BookingSeats)
                .HasForeignKey(bs => bs.ShowTimeSeatId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(bs => !bs.IsDeleted);

            builder.HasIndex(bs => bs.BookingId);
        }
    }
}
