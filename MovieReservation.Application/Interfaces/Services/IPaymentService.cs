using MovieReservation.Application.DTOs.Common;
using MovieReservation.Application.DTOs.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<ServiceResponse<PaymentDto>> ProcessPaymentAsync(ProcessPaymentDto processPaymentDto);
        Task<ServiceResponse<PaymentDto>> GetPaymentByIdAsync(int id);
        Task<ServiceResponse<PaymentDto>> GetPaymentByBookingAsync(int bookingId);
        Task<ServiceResponse<IEnumerable<PaymentDto>>> GetUserPaymentsAsync(string userId);
        Task<ServiceResponse<bool>> RefundPaymentAsync(int paymentId);
        Task<ServiceResponse<PaymentDto>> GetPaymentByTransactionIdAsync(string transactionId);
    }
}
