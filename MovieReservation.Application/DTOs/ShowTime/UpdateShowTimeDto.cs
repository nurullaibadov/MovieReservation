using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.DTOs.ShowTime
{
    public class UpdateShowTimeDto
    {
        public int? MovieId { get; set; }
        public int? HallId { get; set; }
        public DateTime? StartTime { get; set; }

        [Range(0.01, 10000, ErrorMessage = "Price must be between 0.01 and 10000")]
        public decimal? BasePrice { get; set; }
    }
}
