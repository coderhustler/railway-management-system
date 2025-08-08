using System.ComponentModel.DataAnnotations;

namespace RailWayManager.Dtos
{
    public class AddPassengerDto
    {
        [Required]
        public int PassengerGroupId { get; set; } // Provided from the BookTicket API response.
                
        [Required]
        public string Name { get; set; }
        
        [Required]
        public int Age { get; set; }
        
        [Required]
        public string Gender { get; set; }
        
        [Required]
        public string Address { get; set; }
        
        [Required]
        public int TrainId { get; set; } // Must match the TrainId in the Booking.
    }
}
