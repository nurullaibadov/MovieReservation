using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendWelcomeEmailAsync(string to, string userName);
        Task SendPasswordResetEmailAsync(string to, string resetLink);
        Task SendEmailConfirmationAsync(string to, string confirmationLink);
        Task SendBookingConfirmationAsync(string to, string bookingNumber, decimal amount);
        Task SendBookingCancellationAsync(string to, string bookingNumber);
    }
}
