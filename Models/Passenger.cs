using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RailWayManager.Models
{
    public class Passenger
    {
        [Key]
        public int PassengerId { get; set; }  // Auto-incremented primary key for each passenger detail row.
        
        // Foreign key: Each passenger row is linked to a Passenger Group.
        // We are using BookingId (as PassengerGroupId) to group passengers.
        [Required]
        public int PassengerGroupId { get; set; }
        
        [ForeignKey("Booking")]
        public int? BookingId { get; set; }
        [JsonIgnore]
        public Booking Booking { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Required]
        public int Age { get; set; }
        
        [Required]
        public string Gender { get; set; }
        
        [Required]
        public string Address { get; set; }
        
        [Required]
        public int TrainId { get; set; }
    }
}
