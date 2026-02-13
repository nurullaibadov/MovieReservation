using FluentValidation;
using MovieReservation.Application.DTOs.Booking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Validators
{
    public class CreateBookingDtoValidator : AbstractValidator<CreateBookingDto>
    {
        public CreateBookingDtoValidator()
        {
            RuleFor(x => x.ShowTimeId)
                .GreaterThan(0).WithMessage("ShowTime ID is required");

            RuleFor(x => x.ShowTimeSeatIds)
                .NotEmpty().WithMessage("At least one seat must be selected")
                .Must(x => x.Count <= 10).WithMessage("Cannot book more than 10 seats at once");
        }
    }
}
