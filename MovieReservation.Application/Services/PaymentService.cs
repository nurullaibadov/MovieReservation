using AutoMapper;
using MovieReservation.Application.DTOs.Common;
using MovieReservation.Application.DTOs.Payment;
using MovieReservation.Application.Interfaces.Repositories;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Entities;
using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IBookingService _bookingService;

        public PaymentService(IUnitOfWork unitOfWork, IMapper mapper, IBookingService bookingService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _bookingService = bookingService;
        }

        public async Task<ServiceResponse<PaymentDto>> ProcessPaymentAsync(ProcessPaymentDto processPaymentDto)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                // Validate booking
                var booking = await _unitOfWork.Bookings.GetBookingWithDetailsAsync(processPaymentDto.BookingId);
                if (booking == null)
                {
                    return ServiceResponse<PaymentDto>.FailureResponse("Booking not found");
                }

                if (booking.Status == BookingStatus.Cancelled)
                {
                    return ServiceResponse<PaymentDto>.FailureResponse("Cannot process payment for cancelled booking");
                }

                if (booking.Status == BookingStatus.Confirmed || booking.Status == BookingStatus.Completed)
                {
                    return ServiceResponse<PaymentDto>.FailureResponse("Booking already paid");
                }

                // Check if payment already exists
                var existingPayment = await _unitOfWork.Payments.GetPaymentByBookingAsync(processPaymentDto.BookingId);
                if (existingPayment != null && existingPayment.Status == PaymentStatus.Completed)
                {
                    return ServiceResponse<PaymentDto>.FailureResponse("Payment already completed for this booking");
                }

                // Simulate payment processing (In real scenario, integrate with payment gateway)
                var transactionId = $"TXN{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
                var paymentSuccessful = SimulatePaymentGateway(processPaymentDto);

                var payment = new Payment
                {
                    BookingId = booking.Id,
                    UserId = booking.UserId,
                    Amount = booking.TotalAmount,
                    PaymentMethod = processPaymentDto.PaymentMethod,
                    TransactionId = transactionId,
                    Status = paymentSuccessful ? PaymentStatus.Completed : PaymentStatus.Failed,
                    PaymentDate = DateTime.UtcNow,
                    FailureReason = paymentSuccessful ? null : "Payment declined by bank"
                };

                await _unitOfWork.Payments.AddAsync(payment);
                await _unitOfWork.SaveChangesAsync();

                if (paymentSuccessful)
                {
                    // Confirm booking
                    await _bookingService.ConfirmBookingAsync(booking.Id);
                }

                await _unitOfWork.CommitTransactionAsync();

                var paymentDto = _mapper.Map<PaymentDto>(payment);
                return ServiceResponse<PaymentDto>.SuccessResponse(
                    paymentDto,
                    paymentSuccessful ? "Payment processed successfully" : "Payment failed");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return ServiceResponse<PaymentDto>.FailureResponse($"Payment processing failed: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<PaymentDto>> GetPaymentByIdAsync(int id)
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(id);
            if (payment == null)
            {
                return ServiceResponse<PaymentDto>.FailureResponse("Payment not found");
            }

            var paymentDto = _mapper.Map<PaymentDto>(payment);
            return ServiceResponse<PaymentDto>.SuccessResponse(paymentDto);
        }

        public async Task<ServiceResponse<PaymentDto>> GetPaymentByBookingAsync(int bookingId)
        {
            var payment = await _unitOfWork.Payments.GetPaymentByBookingAsync(bookingId);
            if (payment == null)
            {
                return ServiceResponse<PaymentDto>.FailureResponse("Payment not found for this booking");
            }

            var paymentDto = _mapper.Map<PaymentDto>(payment);
            return ServiceResponse<PaymentDto>.SuccessResponse(paymentDto);
        }

        public async Task<ServiceResponse<IEnumerable<PaymentDto>>> GetUserPaymentsAsync(string userId)
        {
            var payments = await _unitOfWork.Payments.GetPaymentsByUserAsync(userId);
            var paymentDtos = _mapper.Map<IEnumerable<PaymentDto>>(payments);
            return ServiceResponse<IEnumerable<PaymentDto>>.SuccessResponse(paymentDtos);
        }

        public async Task<ServiceResponse<bool>> RefundPaymentAsync(int paymentId)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var payment = await _unitOfWork.Payments.GetByIdAsync(paymentId);
                if (payment == null)
                {
                    return ServiceResponse<bool>.FailureResponse("Payment not found");
                }

                if (payment.Status != PaymentStatus.Completed)
                {
                    return ServiceResponse<bool>.FailureResponse("Only completed payments can be refunded");
                }

                if (payment.Status == PaymentStatus.Refunded)
                {
                    return ServiceResponse<bool>.FailureResponse("Payment already refunded");
                }

                // Simulate refund processing
                payment.Status = PaymentStatus.Refunded;
                await _unitOfWork.Payments.UpdateAsync(payment);

                await _unitOfWork.CommitTransactionAsync();

                return ServiceResponse<bool>.SuccessResponse(true, "Payment refunded successfully");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return ServiceResponse<bool>.FailureResponse($"Refund failed: {ex.Message}");
            }
        }

        public async Task<ServiceResponse<PaymentDto>> GetPaymentByTransactionIdAsync(string transactionId)
        {
            var payment = await _unitOfWork.Payments.GetPaymentByTransactionIdAsync(transactionId);
            if (payment == null)
            {
                return ServiceResponse<PaymentDto>.FailureResponse("Payment not found");
            }

            var paymentDto = _mapper.Map<PaymentDto>(payment);
            return ServiceResponse<PaymentDto>.SuccessResponse(paymentDto);
        }

        // Simulate payment gateway - In real scenario, integrate with Stripe, PayPal, etc.
        private bool SimulatePaymentGateway(ProcessPaymentDto paymentDto)
        {
            // Simple validation
            if (string.IsNullOrEmpty(paymentDto.CardNumber) ||
                string.IsNullOrEmpty(paymentDto.Cvv) ||
                paymentDto.ExpiryYear < DateTime.UtcNow.Year)
            {
                return false;
            }

            // 90% success rate for simulation
            return new Random().Next(1, 100) <= 90;
        }
    }
}
