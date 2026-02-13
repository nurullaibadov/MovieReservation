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
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.BookingNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(b => b.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(b => b.CancellationReason)
                .HasMaxLength(500);

            builder.HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.ShowTime)
                .WithMany(st => st.Bookings)
                .HasForeignKey(b => b.ShowTimeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(b => !b.IsDeleted);

            builder.HasIndex(b => b.BookingNumber).IsUnique();
            builder.HasIndex(b => b.UserId);
            builder.HasIndex(b => b.ShowTimeId);
            builder.HasIndex(b => b.Status);
        }
    }
}
