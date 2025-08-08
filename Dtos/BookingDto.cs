using System;
using System.ComponentModel.DataAnnotations;

namespace RailWayManager.Dtos
{
    public class BookingDto
    {
        [Required]
        public int TrainId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "At least one seat must be booked")]
        public int RequiredSeats { get; set; }
        
        [Required]
        public string Source { get; set; }
        
        [Required]
        public string Destination { get; set; }
        
        [Required]
        public DateTime BookingDate { get; set; }
        
        [Required]
        public string QuotaType { get; set; }  // "General" or "Tatkal"
        
        [Required]
        public string SeatType { get; set; }   // "AC" or "Sleeper"
    }
}
