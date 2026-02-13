using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Repositories
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<Payment?> GetPaymentByBookingAsync(int bookingId);
        Task<IEnumerable<Payment>> GetPaymentsByUserAsync(string userId);
        Task<Payment?> GetPaymentByTransactionIdAsync(string transactionId);
        Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(PaymentStatus status);
    }
}
