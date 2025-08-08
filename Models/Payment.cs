using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RailWayManager.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [ForeignKey("Booking")]
        public int BookingId { get; set; }
        public double TotalAmount { get; set; }

        public double AmountPaid { get; set; } = 0;
        public string PaymentStatus { get; set; } = "pending";
        public DateTime PaymentDateTime { get; set; } = DateTime.Now;
        public string? CardNo { get; set; }
        public string? BankNo { get; set; }

        [JsonIgnore]
        public Booking Booking { get; set; }
    }
}
