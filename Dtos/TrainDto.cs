using System;
using System.ComponentModel.DataAnnotations;
using RailWayManager.Validations;

namespace RailWayManager.Dtos
{
    public class TrainDto
    {
        [Required]
        public string TrainName { get; set; }
        
        [Required]
        public string Source { get; set; }
        
        [Required]
        public string Destination { get; set; }
        
        // Validate that departure date is greater than today.
        [Required]
        [FutureDate]
        public DateTime DepartureDate { get; set; }
        
        // Validate that arrival date is greater than today.
        [Required]
        [FutureDate]
        public DateTime ArrivalDate { get; set; }

        // Removed TicketFare and AvailableSeats

        // Quota details for General quota.
        [Required]
        public int GeneralAcSeats { get; set; }
        [Required]
        public int GeneralSleeperSeats { get; set; }
        [Required]
        public double GeneralAcFare { get; set; }
        [Required]
        public double GeneralSleeperFare { get; set; }

        // Quota details for Tatkal quota.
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
