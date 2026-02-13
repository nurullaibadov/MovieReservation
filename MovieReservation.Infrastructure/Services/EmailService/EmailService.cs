using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MovieReservation.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Infrastructure.Services.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_configuration["EmailSettings:From"]));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = body };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(
                _configuration["EmailSettings:SmtpServer"],
                int.Parse(_configuration["EmailSettings:Port"] ?? "587"),
                SecureSocketOptions.StartTls
            );

            await smtp.AuthenticateAsync(
                _configuration["EmailSettings:Username"],
                _configuration["EmailSettings:Password"]
            );

            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);
        }

        public async Task SendWelcomeEmailAsync(string to, string userName)
        {
            var subject = "Welcome to Movie Reservation System!";
            var body = $@"
                <html>
                <body>
                    <h2>Welcome {userName}!</h2>
                    <p>Thank you for registering with our Movie Reservation System.</p>
                    <p>You can now browse movies, book tickets, and enjoy the best movie experience!</p>
                    <br/>
                    <p>Best regards,</p>
                    <p>Movie Reservation Team</p>
                </body>
                </html>
            ";

            await SendEmailAsync(to, subject, body);
        }

        public async Task SendPasswordResetEmailAsync(string to, string resetLink)
        {
            var subject = "Password Reset Request";
            var body = $@"
                <html>
                <body>
                    <h2>Password Reset</h2>
                    <p>You requested to reset your password.</p>
                    <p>Please click the link below to reset your password:</p>
                    <a href='{resetLink}'>Reset Password</a>
                    <p>This link will expire in 1 hour.</p>
                    <p>If you didn't request this, please ignore this email.</p>
                    <br/>
                    <p>Best regards,</p>
                    <p>Movie Reservation Team</p>
                </body>
                </html>
            ";

            await SendEmailAsync(to, subject, body);
        }

        public async Task SendEmailConfirmationAsync(string to, string confirmationLink)
        {
            var subject = "Confirm Your Email";
            var body = $@"
                <html>
                <body>
                    <h2>Email Confirmation</h2>
                    <p>Please confirm your email address by clicking the link below:</p>
                    <a href='{confirmationLink}'>Confirm Email</a>
                    <br/>
                    <p>Best regards,</p>
                    <p>Movie Reservation Team</p>
                </body>
                </html>
            ";

            await SendEmailAsync(to, subject, body);
        }

        public async Task SendBookingConfirmationAsync(string to, string bookingNumber, decimal amount)
        {
            var subject = $"Booking Confirmation - {bookingNumber}";
            var body = $@"
                <html>
                <body>
                    <h2>Booking Confirmed!</h2>
                    <p>Your booking has been confirmed.</p>
                    <p><strong>Booking Number:</strong> {bookingNumber}</p>
                    <p><strong>Total Amount:</strong> ${amount:F2}</p>
                    <p>Please show this booking number at the theater.</p>
                    <br/>
                    <p>Enjoy your movie!</p>
                    <p>Movie Reservation Team</p>
                </body>
                </html>
            ";

            await SendEmailAsync(to, subject, body);
        }

        public async Task SendBookingCancellationAsync(string to, string bookingNumber)
        {
            var subject = $"Booking Cancelled - {bookingNumber}";
            var body = $@"
                <html>
                <body>
                    <h2>Booking Cancelled</h2>
                    <p>Your booking {bookingNumber} has been cancelled.</p>
                    <p>Your refund will be processed within 5-7 business days.</p>
                    <br/>
                    <p>Best regards,</p>
                    <p>Movie Reservation Team</p>
                </body>
                </html>
            ";

            await SendEmailAsync(to, subject, body);
        }
    }
}
