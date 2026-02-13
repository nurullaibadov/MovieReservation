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
    public class ShowTimeSeatConfiguration : IEntityTypeConfiguration<ShowTimeSeat>
    {
        public void Configure(EntityTypeBuilder<ShowTimeSeat> builder)
        {
            builder.HasKey(sts => sts.Id);

            builder.Property(sts => sts.Price)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(sts => sts.ShowTime)
                .WithMany(st => st.ShowTimeSeats)
                .HasForeignKey(sts => sts.ShowTimeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sts => sts.Seat)
                .WithMany(s => s.ShowTimeSeats)
                .HasForeignKey(sts => sts.SeatId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(sts => !sts.IsDeleted);

            builder.HasIndex(sts => new { sts.ShowTimeId, sts.SeatId }).IsUnique();
        }
    }
}
