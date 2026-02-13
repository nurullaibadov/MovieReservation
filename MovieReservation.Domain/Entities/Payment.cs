using MovieReservation.Domain.Common;
using MovieReservation.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Domain.Entities
{
    public class Payment : BaseEntity
    {
        public int BookingId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty; // CreditCard, DebitCard, PayPal, etc.
        public string TransactionId { get; set; } = string.Empty;
        public PaymentStatus Status { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public string? FailureReason { get; set; }

        // Navigation Properties
        public virtual Booking Booking { get; set; } = null!;
        public virtual ApplicationUser User { get; set; } = null!;
    }
}
