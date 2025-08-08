using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RailWayManager.Data;
using RailWayManager.Models;

namespace RailWayManager.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Ensure that only authenticated users can add or query passenger details.
    public class PassengerController : ControllerBase
    {
        private readonly RailwayDbContext _context;
        public PassengerController(RailwayDbContext context)
        {
            _context = context;
        }
        
        [HttpPost("AddPassenger")]
        public async Task<IActionResult> AddPassenger([FromBody] Dtos.AddPassengerDto passengerDto)
        {
            var booking = await _context.BookingTable.FirstOrDefaultAsync(b => b.BookingId == passengerDto.PassengerGroupId);
            if (booking == null)
            {
                return NotFound("Passenger group not found. Verify the PassengerGroupId.");
            }
            
            if (booking.TrainId != passengerDto.TrainId)
            {
                return BadRequest("Provided TrainId does not match the booking details.");
            }
            
            var passenger = new Passenger
            {
                PassengerGroupId = passengerDto.PassengerGroupId,
                Name = passengerDto.Name,
                Age = passengerDto.Age,
                Gender = passengerDto.Gender,
                Address = passengerDto.Address,
                TrainId = passengerDto.TrainId,
                BookingId = booking.BookingId
            };
            
            _context.PassengerTable.Add(passenger);
            await _context.SaveChangesAsync();
            
            return Ok(new { Message = "Passenger details added successfully.", PassengerId = passenger.PassengerId });
        }
        
        // Endpoint to retrieve passengers by PassengerGroupId with booking details eagerly loaded.
        [HttpGet("GetPassengersByGroup/{passengerGroupId}")]
        public async Task<IActionResult> GetPassengersByGroup(int passengerGroupId)
        {
            var passengers = await _context.PassengerTable
                                    .Include(p => p.Booking)   // Eagerly load the associated Booking entity.
                                    .ThenInclude(b => b.Train)
                                    .Where(p => p.PassengerGroupId == passengerGroupId)
                                    .ToListAsync();
            
            if (passengers == null || !passengers.Any())
                return NotFound("No passengers found for the provided group.");
            
            return Ok(passengers);
        }
    }
}
