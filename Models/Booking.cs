using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailWayManager.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [ForeignKey("Train")]
        public int TrainId { get; set; }
        public Train Train { get; set; }

        public int RequiredSeats { get; set; }
        public string Source { get; set; }
        public string Destination { get; set; }
        public DateTime BookingDate { get; set; }
        public string BookingStatus { get; set; } = "Active";

        public int TotalSeats { get; set; }       // Should equal RequiredSeats.
        public double TotalFare { get; set; }       // Calculated based on selected quota & seat fare.

        // PNR is generated after payment evaluation.
        public string? PNR { get; set; }

        // NEW: Booking specific selection.
        [Required]
        public string QuotaType { get; set; }   // Expected values: "General" or "Tatkal".
        [Required]
        public string SeatType { get; set; }    // Expected values: "AC" or "Sleeper".

        // Navigation properties.
        public List<Passenger> Passengers { get; set; } = new List<Passenger>();
        public Payment Payment { get; set; }
    }
}
