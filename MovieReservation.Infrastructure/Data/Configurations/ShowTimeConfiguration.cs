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
    public class ShowTimeConfiguration : IEntityTypeConfiguration<ShowTime>
    {
        public void Configure(EntityTypeBuilder<ShowTime> builder)
        {
            builder.HasKey(st => st.Id);

            builder.Property(st => st.BasePrice)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(st => st.Movie)
                .WithMany(m => m.ShowTimes)
                .HasForeignKey(st => st.MovieId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(st => st.Hall)
                .WithMany(h => h.ShowTimes)
                .HasForeignKey(st => st.HallId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(st => !st.IsDeleted);

            builder.HasIndex(st => st.StartTime);
            builder.HasIndex(st => st.MovieId);
            builder.HasIndex(st => st.HallId);
        }
    }
}
