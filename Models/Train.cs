using System;
using System.ComponentModel.DataAnnotations;

namespace RailWayManager.Models
{
    public class Train
    {
        [Key]
        public int TrainId { get; set; }
        
        public string TrainName { get; set; }
        public string Source { get; set; }
        public string Destination { get; set; }
        public DateTime DepartureDate { get; set; }
        public DateTime ArrivalDate { get; set; }
        
        // Removed: public int AvailableSeats { get; set; } = 100;
        // Removed: public double TicketFare { get; set; }

        public bool IsCancelled { get; set; } = false;
        
        // Quota and Seat details for General quota.
        [Required]
        public int GeneralAcSeats { get; set; }
        [Required]
        public int GeneralSleeperSeats { get; set; }
        [Required]
        public double GeneralAcFare { get; set; }
        [Required]
        public double GeneralSleeperFare { get; set; }

        // Quota and Seat details for Tatkal quota.
        [Required]
        public int TatkalAcSeats { get; set; }
        [Required]
        public int TatkalSleeperSeats { get; set; }
        [Required]
        public double TatkalAcFare { get; set; }
        [Required]
        public double TatkalSleeperFare { get; set; }
    }
}
