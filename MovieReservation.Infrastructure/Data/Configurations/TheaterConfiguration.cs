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
    public class TheaterConfiguration : IEntityTypeConfiguration<Theater>
    {
        public void Configure(EntityTypeBuilder<Theater> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(t => t.Address)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(t => t.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.State)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.ZipCode)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(t => t.Phone)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(t => t.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.Latitude)
                .HasColumnType("decimal(10,7)");

            builder.Property(t => t.Longitude)
                .HasColumnType("decimal(10,7)");

            builder.HasQueryFilter(t => !t.IsDeleted);

            builder.HasIndex(t => t.City);
        }
    }

}
