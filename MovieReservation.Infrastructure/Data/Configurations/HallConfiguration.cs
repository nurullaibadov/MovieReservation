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
    public class HallConfiguration : IEntityTypeConfiguration<Hall>
    {
        public void Configure(EntityTypeBuilder<Hall> builder)
        {
            builder.HasKey(h => h.Id);

            builder.Property(h => h.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasOne(h => h.Theater)
                .WithMany(t => t.Halls)
                .HasForeignKey(h => h.TheaterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(h => !h.IsDeleted);

            builder.HasIndex(h => h.TheaterId);
        }
    }
}
